-- 01 • Khởi tạo CinemaDB cho dự án quản lý rạp chiếu phim.
-- SQL Server local sẽ tạo CinemaDB nếu chưa có. Trên Azure SQL, kết nối
-- trực tiếp tới CinemaDB trống đã tạo sẵn. Chạy toàn bộ file bằng SSMS.
-- Đã có dữ liệu thì dùng 03_UpdateDatabase.sql. Cài mới xong có thể chạy
-- 02_DemoData.sql để thêm phim, poster, phòng, ghế và suất chiếu mẫu.

IF SERVERPROPERTY('EngineEdition') <> 5 AND DB_ID(N'CinemaDB') IS NULL
    EXEC(N'CREATE DATABASE [CinemaDB]');
GO
USE [CinemaDB];

-- Dùng cửa sổ truy vấn riêng để không ảnh hưởng đến giao dịch đang mở.
IF @@TRANCOUNT <> 0
BEGIN
    RAISERROR(N'Hãy chạy script trong cửa sổ không có giao dịch đang mở.', 16, 1);
    RETURN;
END;
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 51010, N'CinemaDB đã có bảng. Hãy kiểm tra database và dùng 03_UpdateDatabase.sql để nâng cấp.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Tạo bảng và ràng buộc.
    -- 1. Bảng Tài khoản đăng nhập
    CREATE TABLE dbo.TaiKhoan (
        TenDangNhap VARCHAR(50) PRIMARY KEY,
        MatKhauHash VARCHAR(256) NOT NULL,
        Quyen NVARCHAR(20) NOT NULL CHECK (Quyen IN (N'Admin', N'KhachHang')),
        TrangThai BIT NOT NULL DEFAULT 1 -- 1: Hoạt động, 0: Khóa
    );

    -- 2. Bảng Khách hàng
    CREATE TABLE dbo.KhachHang (
        MaKH INT IDENTITY(1,1) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        NgaySinh DATE NULL,
        SoDienThoai VARCHAR(15) NOT NULL UNIQUE,
        Email VARCHAR(100),
        DiemTichLuy INT NOT NULL DEFAULT 0 CHECK (DiemTichLuy >= 0),
        TrangThai BIT NOT NULL DEFAULT 1,
        TenDangNhap VARCHAR(50) UNIQUE FOREIGN KEY
            REFERENCES dbo.TaiKhoan(TenDangNhap) ON DELETE CASCADE,
        AnhDaiDien VARBINARY(MAX) NULL,
        DuongDanAnhDaiDien NVARCHAR(500) NULL,
        DiemChoThuHoi INT NOT NULL DEFAULT 0 CHECK (DiemChoThuHoi >= 0)
    );

    -- 3. Bảng Thể loại phim
    CREATE TABLE dbo.TheLoai (
        MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenTheLoai NVARCHAR(100) NOT NULL UNIQUE
    );

    -- 4. Bảng Phim
    CREATE TABLE dbo.Phim (
        MaPhim INT IDENTITY(1,1) PRIMARY KEY,
        TenPhim NVARCHAR(200) NOT NULL,
        ThoiLuong INT NOT NULL CHECK (ThoiLuong > 0),
        NgayKhoiChieu DATE NOT NULL,
        Poster NVARCHAR(500),
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang chiếu',
        QuocGia NVARCHAR(50) NULL,
        DoTuoi VARCHAR(10) NULL,
        Trailer NVARCHAR(500) NULL,
        MoTa NVARCHAR(MAX) NULL
    );

    -- 5. Bảng trung gian Phim_TheLoai (Quan hệ N-N)
    CREATE TABLE dbo.Phim_TheLoai (
        MaPhim INT NOT NULL FOREIGN KEY REFERENCES dbo.Phim(MaPhim) ON DELETE CASCADE,
        MaTheLoai INT NOT NULL FOREIGN KEY REFERENCES dbo.TheLoai(MaTheLoai) ON DELETE CASCADE,
        PRIMARY KEY (MaPhim, MaTheLoai)
    );

    -- 6. Bảng Phòng chiếu
    CREATE TABLE dbo.PhongChieu (
        MaPhong INT IDENTITY(1,1) PRIMARY KEY,
        TenPhong NVARCHAR(50) NOT NULL UNIQUE,
        -- NULL tự chia lối đi, 0 không chia.
        LoiDiSauCot INT NULL CHECK (LoiDiSauCot BETWEEN 0 AND 19),
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động' -- Hoạt động / Bảo trì
    );

    -- 7. Bảng Ghế từng phòng
    CREATE TABLE dbo.Ghe (
        MaGhe INT IDENTITY(1,1) PRIMARY KEY,
        MaPhong INT NOT NULL FOREIGN KEY REFERENCES dbo.PhongChieu(MaPhong) ON DELETE CASCADE,
        TenGhe VARCHAR(10) NOT NULL,
        LoaiGhe NVARCHAR(20) NOT NULL DEFAULT N'Thường' CHECK (LoaiGhe IN (N'Thường', N'VIP')),
        PhuThu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (PhuThu >= 0),
        -- 0 là ghế đơn, 1 và 2 là nửa trái và phải của ghế đôi.
        ViTriDoi TINYINT NOT NULL DEFAULT 0 CHECK (ViTriDoi BETWEEN 0 AND 2),
        BiKhoa BIT NOT NULL DEFAULT 0,
        BoTrong BIT NOT NULL DEFAULT 0,
        CONSTRAINT UQ_Phong_TenGhe UNIQUE (MaPhong, TenGhe)
    );

    -- 8. Bảng Lịch chiếu (Suất chiếu)
    CREATE TABLE dbo.LichChieu (
        MaLichChieu INT IDENTITY(1,1) PRIMARY KEY,
        MaPhim INT NOT NULL FOREIGN KEY REFERENCES dbo.Phim(MaPhim),
        MaPhong INT NOT NULL FOREIGN KEY REFERENCES dbo.PhongChieu(MaPhong),
        ThoiGianBatDau DATETIME NOT NULL,
        ThoiGianKetThuc DATETIME NOT NULL,
        GiaVeCoBan DECIMAL(18,2) NOT NULL CHECK (GiaVeCoBan > 0),
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Sắp chiếu',
        CONSTRAINT CHK_ThoiGianChieu CHECK (ThoiGianKetThuc > ThoiGianBatDau)
    );

    -- 9. Bảng Dịch vụ (Bắp & Nước)
    CREATE TABLE dbo.DichVu (
        MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
        TenDichVu NVARCHAR(100) NOT NULL,
        LoaiDichVu NVARCHAR(30) NULL,
        MoTa NVARCHAR(500) NULL,
        DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
        HinhAnh NVARCHAR(500),
        TrangThai BIT NOT NULL DEFAULT 1 -- 1: Đang bán, 0: Ngừng bán
    );

    -- 10. Bảng Hóa đơn đặt vé & dịch vụ
    CREATE TABLE dbo.HoaDon (
        MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
        NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_NgayLap_VN DEFAULT (DATEADD(HOUR, 7, GETUTCDATE())),
        MaKH INT NULL FOREIGN KEY REFERENCES dbo.KhachHang(MaKH),
        TienVe DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienVe >= 0),
        TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
        GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
        TongTien DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
        PhuongThucThanhToan NVARCHAR(50) DEFAULT N'Tiền mặt / QR',
        TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Đã thanh toán',
        DiemDaDung INT NOT NULL DEFAULT 0 CHECK (DiemDaDung >= 0),
        DiemDaCong INT NULL CHECK (DiemDaCong >= 0),
        CONSTRAINT CK_HoaDon_TongTien CHECK (TongTien = TienVe + TienDichVu - GiamGia)
    );

    -- 11. Bảng Vé xem phim đã đặt
    CREATE TABLE dbo.Ve (
        MaVe INT IDENTITY(1,1) PRIMARY KEY,
        MaLichChieu INT NOT NULL FOREIGN KEY REFERENCES dbo.LichChieu(MaLichChieu),
        MaGhe INT NOT NULL FOREIGN KEY REFERENCES dbo.Ghe(MaGhe),
        MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHoaDon) ON DELETE CASCADE,
        GiaVe DECIMAL(18,2) NOT NULL CHECK (GiaVe >= 0),
        LoaiGheLucDat NVARCHAR(20) NULL,
        CONSTRAINT UQ_SuatChieu_Ghe UNIQUE (MaLichChieu, MaGhe) -- Chống đặt trùng ghế trong 1 suất
    );

    -- 12. Bảng Chi tiết dịch vụ (Bắp nước mua kèm hóa đơn)
    CREATE TABLE dbo.ChiTietDichVu (
        MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHoaDon) ON DELETE CASCADE,
        MaDichVu INT NOT NULL FOREIGN KEY REFERENCES dbo.DichVu(MaDichVu),
        SoLuong INT NOT NULL CHECK (SoLuong > 0),
        DonGiaBan DECIMAL(18,2) NOT NULL CHECK (DonGiaBan >= 0),
        ThanhTien AS (SoLuong * DonGiaBan) PERSISTED,
        PRIMARY KEY (MaHoaDon, MaDichVu)
    );

    -- Chỉ mục cho lịch chiếu, lịch sử đặt vé và tra cứu hóa đơn.
    CREATE NONCLUSTERED INDEX IX_LichChieu_MaPhong_ThoiGian
    ON dbo.LichChieu (MaPhong, ThoiGianBatDau)
    INCLUDE (ThoiGianKetThuc);

    CREATE NONCLUSTERED INDEX IX_LichChieu_MaPhim_ThoiGian
    ON dbo.LichChieu (MaPhim, ThoiGianBatDau);

    CREATE NONCLUSTERED INDEX IX_HoaDon_MaKH_NgayLap
    ON dbo.HoaDon (MaKH, NgayLap DESC);

    CREATE NONCLUSTERED INDEX IX_Ve_MaHoaDon
    ON dbo.Ve (MaHoaDon);

    -- Mỗi định nghĩa dưới đây cần một batch riêng. sp_executesql giữ các
    -- batch trong cùng giao dịch để có thể hoàn tác toàn bộ khi một bước lỗi.
    EXEC sys.sp_executesql N'CREATE TYPE dbo.DanhSachGheDat AS TABLE
    (
        MaGhe INT NOT NULL PRIMARY KEY
    );';

    EXEC sys.sp_executesql N'CREATE TYPE dbo.DanhSachDichVuDat AS TABLE
    (
        MaDichVu INT NOT NULL PRIMARY KEY,
        SoLuong INT NOT NULL
    );';

    -- Lịch chiếu và khoảng nghỉ 15 phút giữa các suất.
    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_ChongTrungLichChieu
    ON dbo.LichChieu
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        IF EXISTS (
            SELECT 1
            FROM inserted i
            JOIN dbo.LichChieu lc WITH (UPDLOCK, HOLDLOCK)
                ON i.MaPhong = lc.MaPhong
                AND i.MaLichChieu <> lc.MaLichChieu
            WHERE
                i.ThoiGianBatDau < DATEADD(MINUTE, 15, lc.ThoiGianKetThuc)
                AND lc.ThoiGianBatDau < DATEADD(MINUTE, 15, i.ThoiGianKetThuc)
        )
            THROW 50001, N''Lịch chiếu bị trùng hoặc không đủ thời gian dọn phòng!'', 1;
    END;';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.usp_KiemTraTrungLichChieu
        @MaPhong INT,
        @ThoiGianBatDau DATETIME,
        @ThoiGianKetThuc DATETIME,
        @MaLichChieu INT = NULL
    AS
    BEGIN
        SET NOCOUNT ON;

        IF @ThoiGianKetThuc <= @ThoiGianBatDau
            THROW 50002, N''Thời gian chiếu không hợp lệ!'', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.LichChieu
            WHERE MaPhong = @MaPhong
                AND (
                    @MaLichChieu IS NULL
                    OR MaLichChieu <> @MaLichChieu
                )
                AND @ThoiGianBatDau < DATEADD(MINUTE, 15, ThoiGianKetThuc)
                AND ThoiGianBatDau < DATEADD(MINUTE, 15, @ThoiGianKetThuc)
        )
            SELECT CAST(1 AS BIT) AS BiTrung;
        ELSE
            SELECT CAST(0 AS BIT) AS BiTrung;
    END;';

    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_KhongDoiPhongLichChieu
    ON dbo.LichChieu
    AFTER UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        -- Chỉ kiểm tra khi UPDATE thuộc tính MaPhong
        IF NOT UPDATE(MaPhong)
            RETURN;

        IF EXISTS (
            SELECT 1
            FROM inserted i
            JOIN deleted d
                ON i.MaLichChieu = d.MaLichChieu
            JOIN dbo.Ve v WITH (UPDLOCK, HOLDLOCK)
                ON i.MaLichChieu = v.MaLichChieu

            -- Mã phòng mới khác mã phòng cũ
            WHERE i.MaPhong <> d.MaPhong
        )
        BEGIN
            ;THROW 50012,
                N''Không thể đổi phòng của suất chiếu đã bán vé!'', 1;
        END;
    END;';

    -- Sơ đồ phòng, trạng thái ghế và loại ghế tại thời điểm bán vé.
    EXEC sys.sp_executesql N'CREATE VIEW dbo.vw_SoDoGhe
    AS
        SELECT g.MaGhe, g.MaPhong, g.TenGhe, g.PhuThu, g.ViTriDoi, g.BiKhoa, g.BoTrong, p.LoiDiSauCot,
               CASE WHEN g.ViTriDoi <> 0 THEN N''Đôi'' ELSE g.LoaiGhe END AS LoaiGhe
        FROM dbo.Ghe g JOIN dbo.PhongChieu p ON p.MaPhong = g.MaPhong;';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.usp_LayDanhSachGheTheoSuatChieu
        @MaLichChieu INT
    AS
    BEGIN
        SET NOCOUNT ON;

        -- Kiểm tra suất chiếu có tồn tại không
        IF NOT EXISTS (
            SELECT 1
            FROM dbo.LichChieu
            WHERE MaLichChieu = @MaLichChieu
        )
        BEGIN
            ;THROW 50003, N''Suất chiếu không tồn tại!'', 1;
        END;

        SELECT
            g.MaGhe,
            g.TenGhe,
            g.LoaiGhe,
            g.PhuThu,
            lc.GiaVeCoBan,

            -- Tính giá vé
            lc.GiaVeCoBan + g.PhuThu AS GiaVe,

            -- Kiểm tra trạng thái ghế
            CAST(
                CASE
                    WHEN v.MaVe IS NULL THEN 0
                    ELSE 1
                END AS BIT
            ) AS DaDat

        FROM dbo.LichChieu lc

        INNER JOIN dbo.Ghe g
            ON lc.MaPhong = g.MaPhong

        LEFT JOIN dbo.Ve v
            ON v.MaGhe = g.MaGhe
            AND v.MaLichChieu = lc.MaLichChieu

        WHERE lc.MaLichChieu = @MaLichChieu

        ORDER BY g.TenGhe;
    END;';

    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_KiemTraGheThuocPhong
    ON dbo.Ve
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        IF EXISTS (
            SELECT 1
            FROM inserted i
            INNER JOIN dbo.Ghe g
                ON i.MaGhe = g.MaGhe
            INNER JOIN dbo.LichChieu lc
                ON i.MaLichChieu = lc.MaLichChieu
            WHERE g.MaPhong <> lc.MaPhong
        )
        BEGIN
            ;THROW 50004,
                N''Ghế không thuộc phòng của suất chiếu!'', 1;
        END;
    END;';

    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_KhongChuyenGheDaBan
    ON dbo.Ghe
    AFTER UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        -- Chỉ kiểm tra khi UPDATE thuộc tính MaPhong
        IF NOT UPDATE(MaPhong)
            RETURN;

        IF EXISTS (
            SELECT 1
            FROM inserted i
            JOIN deleted d
                ON i.MaGhe = d.MaGhe
            JOIN dbo.Ve v WITH (UPDLOCK, HOLDLOCK)
                ON i.MaGhe = v.MaGhe

            -- Kiểm tra ghế có bị chuyển phòng không
            WHERE i.MaPhong <> d.MaPhong
        )
        BEGIN
            ;THROW 50013,
                N''Không thể chuyển ghế đã có vé sang phòng khác!'', 1;
        END;
    END;';

    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_KiemTraViTriGhe
    ON dbo.Ve AFTER INSERT
    AS
    BEGIN
        SET NOCOUNT ON;
        IF EXISTS (
            SELECT 1 FROM inserted i JOIN dbo.vw_SoDoGhe g ON g.MaGhe = i.MaGhe
            WHERE g.BiKhoa = 1 OR g.BoTrong = 1 OR (g.ViTriDoi <> 0 AND NOT EXISTS (
                SELECT 1 FROM inserted j JOIN dbo.vw_SoDoGhe h ON h.MaGhe = j.MaGhe
                WHERE j.MaLichChieu = i.MaLichChieu AND j.MaHoaDon = i.MaHoaDon
                  AND h.MaPhong = g.MaPhong AND h.ViTriDoi = 3 - g.ViTriDoi
                  AND LEFT(h.TenGhe, 1) = LEFT(g.TenGhe, 1)
                  AND TRY_CONVERT(int, SUBSTRING(h.TenGhe, 2, 9)) =
                      TRY_CONVERT(int, SUBSTRING(g.TenGhe, 2, 9)) + CASE g.ViTriDoi WHEN 1 THEN 1 ELSE -1 END
            ))
        )
            THROW 50013, N''Ghế không khả dụng hoặc chưa chọn đủ cặp ghế đôi.'', 1;

        UPDATE v SET LoaiGheLucDat = g.LoaiGhe
        FROM dbo.Ve v JOIN inserted i ON v.MaVe = i.MaVe
        JOIN dbo.vw_SoDoGhe g ON g.MaGhe = v.MaGhe;
    END;';

    -- Điểm thành viên và thanh toán theo giờ Việt Nam.
    EXEC sys.sp_executesql N'CREATE TRIGGER dbo.trg_DiemHoaDon
    ON dbo.HoaDon
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;
        -- Chỉ ghi nhận chênh lệch. Cập nhật lại cùng trạng thái không cộng hoặc hoàn hai lần.
        ;WITH BienDong AS (
            SELECT MaKH, CAST(DiemDaCong AS BIGINT) - DiemDaDung AS Diem
            FROM inserted
            WHERE MaKH IS NOT NULL AND DiemDaCong IS NOT NULL AND TrangThaiThanhToan = N''Đã thanh toán''
            UNION ALL
            SELECT MaKH, CAST(DiemDaDung AS BIGINT) - DiemDaCong
            FROM deleted
            WHERE MaKH IS NOT NULL AND DiemDaCong IS NOT NULL AND TrangThaiThanhToan = N''Đã thanh toán''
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
    END;';

    EXEC sys.sp_executesql N'CREATE PROCEDURE dbo.usp_ThanhToanDatVe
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
              AND lc.TrangThai = N''Sắp chiếu''
              AND p.TrangThai = N''Hoạt động''
              AND lc.ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE());

            IF @MaPhong IS NULL
                THROW 50005, N''Suất chiếu không khả dụng!'', 1;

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
                THROW 50006, N''Khách hàng không hợp lệ!'', 1;

            -- 3. Kiểm tra phương thức thanh toán
            IF @PhuongThucThanhToan IS NULL
               OR @PhuongThucThanhToan NOT IN (N''Tiền mặt'', N''QR'')
                THROW 50007, N''Phương thức thanh toán không hợp lệ!'', 1;

            -- 4. Phải chọn ít nhất một ghế
            IF NOT EXISTS (SELECT 1 FROM @DanhSachGhe)
                THROW 50008, N''Vui lòng chọn ít nhất một ghế!'', 1;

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
                THROW 50004, N''Ghế không thuộc phòng của suất chiếu!'', 1;

            -- 6. Kiểm tra ghế đã được đặt
            IF EXISTS (
                SELECT 1
                FROM dbo.Ve v WITH (UPDLOCK, HOLDLOCK)
                JOIN @DanhSachGhe ds
                    ON v.MaGhe = ds.MaGhe
                WHERE v.MaLichChieu = @MaLichChieu
            )
                THROW 50009, N''Có ghế đã được đặt!'', 1;

            -- 7. Kiểm tra số lượng dịch vụ
            IF EXISTS (
                SELECT 1
                FROM @DanhSachDichVu
                WHERE SoLuong <= 0
            )
                THROW 50010, N''Số lượng dịch vụ không hợp lệ!'', 1;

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
                THROW 50011, N''Dịch vụ không khả dụng!'', 1;

            -- 8. Tính tổng tiền
            SELECT @TienVe = ISNULL(SUM(GiaVe), 0)
            FROM @VeMua;

            SELECT @TienDichVu =
                ISNULL(SUM(SoLuong * DonGiaBan), 0)
            FROM @DichVuMua;

            DECLARE @GiamGia DECIMAL(18,2) = @DiemDaDung * 100.00;
            IF @DiemDaDung IS NULL OR @DiemDaDung < 0 OR @GiamGia > @TienVe + @TienDichVu
                THROW 50012, N''Số điểm đổi vượt quá giá trị đơn hàng!'', 1;

            -- Dòng khách hàng đã được khóa từ bước 2, không dùng điểm vừa kiếm để trả cho chính đơn này.
            IF @DiemDaDung > 0 AND NOT EXISTS (
                SELECT 1 FROM dbo.KhachHang WHERE MaKH = @MaKH AND DiemTichLuy >= @DiemDaDung
            )
                THROW 50012, N''Số dư điểm đã thay đổi. Vui lòng kiểm tra lại đơn hàng.'', 1;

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
                N''Đã thanh toán'',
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
    END;';

    -- Tài khoản mặc định của bản demo. Chỉ tạo khi cài mới.
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, Quyen, TrangThai) VALUES
    ('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin', 1),
    ('khachhang1', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1);

    INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, Email, DiemTichLuy, TenDangNhap) VALUES
    (N'Nguyễn Văn Khách', '0901234567', 'khach1@gmail.com', 100, 'khachhang1');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

PRINT N'Đã khởi tạo CinemaDB. Chạy 02_DemoData.sql nếu cần dữ liệu mẫu.';
GO
