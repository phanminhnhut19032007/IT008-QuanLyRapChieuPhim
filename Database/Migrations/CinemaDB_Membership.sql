-- Chạy trên CinemaDB hiện có. Các batch phải dùng chung một kết nối.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.KhachHang', 'AnhDaiDien') IS NULL
    ALTER TABLE dbo.KhachHang ADD AnhDaiDien VARBINARY(MAX) NULL;
IF COL_LENGTH('dbo.KhachHang', 'DiemChoThuHoi') IS NULL
    ALTER TABLE dbo.KhachHang ADD DiemChoThuHoi INT NOT NULL DEFAULT 0 CHECK (DiemChoThuHoi >= 0);
IF COL_LENGTH('dbo.HoaDon', 'DiemDaDung') IS NULL
    ALTER TABLE dbo.HoaDon ADD DiemDaDung INT NOT NULL DEFAULT 0 CHECK (DiemDaDung >= 0);
-- NULL đánh dấu hóa đơn cũ chưa có nhật ký điểm. Không suy diễn điểm từ dữ liệu mẫu.
IF COL_LENGTH('dbo.HoaDon', 'DiemDaCong') IS NULL
    ALTER TABLE dbo.HoaDon ADD DiemDaCong INT NULL CHECK (DiemDaCong >= 0);
GO

CREATE OR ALTER TRIGGER dbo.trg_DiemHoaDon
ON dbo.HoaDon
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Chỉ ghi nhận chênh lệch. Cập nhật lại cùng trạng thái không cộng hoặc hoàn hai lần.
    ;WITH BienDong AS (
        SELECT MaKH, CAST(DiemDaCong AS BIGINT) - DiemDaDung AS Diem
        FROM inserted
        WHERE MaKH IS NOT NULL AND DiemDaCong IS NOT NULL AND TrangThaiThanhToan = N'Đã thanh toán'
        UNION ALL
        SELECT MaKH, CAST(DiemDaDung AS BIGINT) - DiemDaCong
        FROM deleted
        WHERE MaKH IS NOT NULL AND DiemDaCong IS NOT NULL AND TrangThaiThanhToan = N'Đã thanh toán'
    ), Tong AS (
        SELECT MaKH, SUM(Diem) AS ThayDoi FROM BienDong GROUP BY MaKH HAVING SUM(Diem) <> 0
    )
    UPDATE kh
    SET DiemTichLuy = CASE WHEN so.Du > 0 THEN so.Du ELSE 0 END,
        -- Khi hoàn tiền sau khi đã tiêu điểm, bù phần còn thiếu từ lần tích điểm sau.
        DiemChoThuHoi = CASE WHEN so.Du < 0 THEN -so.Du ELSE 0 END
    FROM dbo.KhachHang kh
    JOIN Tong ON Tong.MaKH = kh.MaKH
    CROSS APPLY (SELECT Tong.ThayDoi + kh.DiemTichLuy - kh.DiemChoThuHoi AS Du) so;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ThanhToanDatVe
    @MaLichChieu INT,
    @MaKH INT,
    @PhuongThucThanhToan NVARCHAR(50),
    @DanhSachGhe dbo.DanhSachGheDat READONLY,
    @DanhSachDichVu dbo.DanhSachDichVuDat READONLY,
    @DiemDaDung INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaPhong INT;
        DECLARE @MaHoaDon INT;
        DECLARE @GiaVeCoBan DECIMAL(18,2);
        DECLARE @TienVe DECIMAL(18,2);
        DECLARE @TienDichVu DECIMAL(18,2);
        DECLARE @TongTien DECIMAL(18,2);
        DECLARE @DiemCong INT = 0;

        -- 1. Kiểm tra suất chiếu
        SELECT
            @MaPhong = lc.MaPhong,
            @GiaVeCoBan = lc.GiaVeCoBan
        FROM dbo.LichChieu lc WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.PhongChieu p WITH (HOLDLOCK)
            ON lc.MaPhong = p.MaPhong
        WHERE lc.MaLichChieu = @MaLichChieu
          AND lc.TrangThai = N'Sắp chiếu'
          AND p.TrangThai = N'Hoạt động'
          AND lc.ThoiGianBatDau > GETDATE();

        IF @MaPhong IS NULL
            THROW 50005, N'Suất chiếu không khả dụng!', 1;

        -- 2. Kiểm tra khách hàng nếu có
        IF @MaKH IS NOT NULL AND NOT EXISTS (
            SELECT 1
            FROM dbo.KhachHang kh WITH (UPDLOCK, HOLDLOCK)
            LEFT JOIN dbo.TaiKhoan tk WITH (HOLDLOCK)
                ON kh.TenDangNhap = tk.TenDangNhap
            WHERE kh.MaKH = @MaKH
              AND kh.TrangThai = 1
              AND (
                  kh.TenDangNhap IS NULL
                  OR tk.TrangThai = 1
              )
        )
            THROW 50006, N'Khách hàng không hợp lệ!', 1;

        -- 3. Kiểm tra phương thức thanh toán
        IF @PhuongThucThanhToan IS NULL
           OR @PhuongThucThanhToan NOT IN (N'Tiền mặt', N'QR')
            THROW 50007, N'Phương thức thanh toán không hợp lệ!', 1;

        -- 4. Phải chọn ít nhất một ghế
        IF NOT EXISTS (SELECT 1 FROM @DanhSachGhe)
            THROW 50008, N'Vui lòng chọn ít nhất một ghế!', 1;

        -- 5. Lấy ghế và tính giá vé từ Database
        DECLARE @VeMua TABLE
        (
            MaGhe INT PRIMARY KEY,
            GiaVe DECIMAL(18,2)
        );

        INSERT INTO @VeMua (MaGhe, GiaVe)
        SELECT
            g.MaGhe,
            @GiaVeCoBan + g.PhuThu
        FROM @DanhSachGhe ds
        JOIN dbo.Ghe g WITH (HOLDLOCK)
            ON ds.MaGhe = g.MaGhe
        WHERE g.MaPhong = @MaPhong;

        IF (SELECT COUNT(*) FROM @VeMua)
           <> (SELECT COUNT(*) FROM @DanhSachGhe)
            THROW 50004, N'Ghế không thuộc phòng của suất chiếu!', 1;

        -- 6. Kiểm tra ghế đã được đặt
        IF EXISTS (
            SELECT 1
            FROM dbo.Ve v WITH (UPDLOCK, HOLDLOCK)
            JOIN @DanhSachGhe ds
                ON v.MaGhe = ds.MaGhe
            WHERE v.MaLichChieu = @MaLichChieu
        )
            THROW 50009, N'Có ghế đã được đặt!', 1;

        -- 7. Kiểm tra số lượng dịch vụ
        IF EXISTS (
            SELECT 1
            FROM @DanhSachDichVu
            WHERE SoLuong <= 0
        )
            THROW 50010, N'Số lượng dịch vụ không hợp lệ!', 1;

        DECLARE @DichVuMua TABLE
        (
            MaDichVu INT PRIMARY KEY,
            SoLuong INT,
            DonGiaBan DECIMAL(18,2)
        );

        INSERT INTO @DichVuMua
            (MaDichVu, SoLuong, DonGiaBan)
        SELECT
            dv.MaDichVu,
            ds.SoLuong,
            dv.DonGia
        FROM @DanhSachDichVu ds
        JOIN dbo.DichVu dv WITH (HOLDLOCK)
            ON ds.MaDichVu = dv.MaDichVu
        WHERE dv.TrangThai = 1;

        IF (SELECT COUNT(*) FROM @DichVuMua)
           <> (SELECT COUNT(*) FROM @DanhSachDichVu)
            THROW 50011, N'Dịch vụ không khả dụng!', 1;

        -- 8. Tính tổng tiền
        SELECT @TienVe = ISNULL(SUM(GiaVe), 0)
        FROM @VeMua;

        SELECT @TienDichVu =
            ISNULL(SUM(SoLuong * DonGiaBan), 0)
        FROM @DichVuMua;

        DECLARE @GiamGia DECIMAL(18,2) = @DiemDaDung * 100.00;
        IF @DiemDaDung IS NULL OR @DiemDaDung < 0 OR @GiamGia > @TienVe + @TienDichVu
            THROW 50012, N'Số điểm đổi vượt quá giá trị đơn hàng!', 1;

        -- Dòng khách hàng đã được khóa từ bước 2, không dùng điểm vừa kiếm để trả cho chính đơn này.
        IF @DiemDaDung > 0 AND NOT EXISTS (
            SELECT 1 FROM dbo.KhachHang WHERE MaKH = @MaKH AND DiemTichLuy >= @DiemDaDung
        )
            THROW 50012, N'Số dư điểm đã thay đổi. Vui lòng kiểm tra lại đơn hàng.', 1;

        SET @TongTien = @TienVe + @TienDichVu - @GiamGia;
        IF @MaKH IS NOT NULL
            SET @DiemCong = CONVERT(INT, FLOOR(@TongTien / 10000.0));

        -- 9. Tạo hóa đơn
        INSERT INTO dbo.HoaDon
        (
            MaKH,
            TienVe,
            TienDichVu,
            GiamGia,
            TongTien,
            PhuongThucThanhToan,
            TrangThaiThanhToan,
            DiemDaDung,
            DiemDaCong
        )
        VALUES
        (
            @MaKH,
            @TienVe,
            @TienDichVu,
            @GiamGia,
            @TongTien,
            @PhuongThucThanhToan,
            N'Đã thanh toán',
            @DiemDaDung,
            @DiemCong
        );

        SET @MaHoaDon = CONVERT(INT, SCOPE_IDENTITY());

        -- 10. Lưu vé
        INSERT INTO dbo.Ve
        (
            MaLichChieu,
            MaGhe,
            MaHoaDon,
            GiaVe
        )
        SELECT
            @MaLichChieu,
            MaGhe,
            @MaHoaDon,
            GiaVe
        FROM @VeMua;

        -- 11. Lưu dịch vụ mua kèm
        INSERT INTO dbo.ChiTietDichVu
        (
            MaHoaDon,
            MaDichVu,
            SoLuong,
            DonGiaBan
        )
        SELECT
            @MaHoaDon,
            MaDichVu,
            SoLuong,
            DonGiaBan
        FROM @DichVuMua;

        -- Số dư được cập nhật một lần bởi trg_DiemHoaDon trong cùng giao dịch.
        COMMIT TRANSACTION;

        SELECT @MaHoaDon AS MaHoaDon, @TienVe AS TienVe, @TienDichVu AS TienDichVu,
               @TongTien AS TongTien, @DiemCong AS DiemCong;
    END TRY
    BEGIN CATCH

        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH;
END;
GO

COMMIT TRANSACTION;
GO
