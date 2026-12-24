-- Khởi tạo CinemaDB cho hệ thống quản lý rạp chiếu phim.
-- Chạy toàn bộ file một lần trong SSMS trước khi mở ứng dụng.
-- Trên SQL Server local, script tạo CinemaDB nếu chưa có.
-- Trên Azure SQL, kết nối trực tiếp tới CinemaDB trống đã tạo sẵn.
-- Sau khi khởi tạo, có thể chạy 02_DemoData.sql để thêm dữ liệu mẫu.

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
    THROW 51010, N'CinemaDB đã có bảng. Script khởi tạo chỉ dùng cho cơ sở dữ liệu trống.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Tài khoản và khách hàng
    CREATE TABLE dbo.TaiKhoan (
        TenDangNhap VARCHAR(50) PRIMARY KEY,
        MatKhauHash VARCHAR(256) NOT NULL,
        Quyen NVARCHAR(20) NOT NULL CHECK (Quyen IN (N'Admin', N'KhachHang')),
        TrangThai BIT NOT NULL DEFAULT 1 -- 1: Hoạt động, 0: Khóa
    );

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

    -- 2. Phim và thể loại
    CREATE TABLE dbo.TheLoai (
        MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
        TenTheLoai NVARCHAR(100) NOT NULL UNIQUE
    );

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

    CREATE TABLE dbo.Phim_TheLoai (
        MaPhim INT NOT NULL FOREIGN KEY REFERENCES dbo.Phim(MaPhim) ON DELETE CASCADE,
        MaTheLoai INT NOT NULL FOREIGN KEY REFERENCES dbo.TheLoai(MaTheLoai) ON DELETE CASCADE,
        PRIMARY KEY (MaPhim, MaTheLoai)
    );

    -- 3. Phòng, ghế và lịch chiếu
    -- Lối đi dọc áp dụng cho cả phòng. Giá trị dương chỉ cột cuối cùng trước khoảng cách giữa hai dãy ghế.
    CREATE TABLE dbo.PhongChieu (
        MaPhong INT IDENTITY(1,1) PRIMARY KEY,
        TenPhong NVARCHAR(50) NOT NULL UNIQUE,
        -- NULL tự chia lối đi, 0 không chia.
        LoiDiSauCot INT NULL CHECK (LoiDiSauCot BETWEEN 0 AND 19),
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động' -- Hoạt động / Bảo trì
    );

    -- Mỗi vị trí có mã riêng trong phòng. Ô bỏ trống vẫn giữ tọa độ, còn ghế bị khóa vẫn là ghế của phòng.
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

    -- 4. Dịch vụ, hóa đơn và vé
    -- Ngừng bán để ẩn món khỏi màn đặt vé mà vẫn giữ thông tin tham chiếu từ hóa đơn cũ.
    CREATE TABLE dbo.DichVu (
        MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
        TenDichVu NVARCHAR(100) NOT NULL,
        LoaiDichVu NVARCHAR(30) NULL,
        MoTa NVARCHAR(500) NULL,
        DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
        HinhAnh NVARCHAR(500),
        TrangThai BIT NOT NULL DEFAULT 1 -- 1: Đang bán, 0: Ngừng bán
    );

    -- Lưu riêng tiền vé, dịch vụ, tiền giảm và số điểm để đối chiếu với báo giá và xử lý biến động điểm sau này.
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

    -- Lưu thông tin lúc thanh toán để vé và hóa đơn vẫn đúng khi danh mục thay đổi.
    CREATE TABLE dbo.Ve (
        MaVe INT IDENTITY(1,1) PRIMARY KEY,
        MaLichChieu INT NOT NULL FOREIGN KEY REFERENCES dbo.LichChieu(MaLichChieu),
        MaGhe INT NOT NULL FOREIGN KEY REFERENCES dbo.Ghe(MaGhe),
        MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHoaDon) ON DELETE CASCADE,
        GiaVe DECIMAL(18,2) NOT NULL CHECK (GiaVe >= 0),
        LoaiGheLucDat NVARCHAR(20) NULL,
        TenPhimLucDat NVARCHAR(200) NULL,
        TenPhongLucDat NVARCHAR(50) NULL,
        -- Cùng một ghế được bán ở nhiều suất. Nếu hai giao dịch cùng ghi một chỗ của cùng suất, ràng buộc này chỉ cho phép một vé.
        CONSTRAINT UQ_SuatChieu_Ghe UNIQUE (MaLichChieu, MaGhe) -- Chống đặt trùng ghế trong 1 suất
    );

    -- Mỗi món xuất hiện một lần trong hóa đơn. Thành tiền tính theo số lượng và đơn giá lúc mua nên không đổi khi danh mục tăng giá.
    CREATE TABLE dbo.ChiTietDichVu (
        MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHoaDon) ON DELETE CASCADE,
        MaDichVu INT NOT NULL FOREIGN KEY REFERENCES dbo.DichVu(MaDichVu),
        SoLuong INT NOT NULL CHECK (SoLuong > 0),
        DonGiaBan DECIMAL(18,2) NOT NULL CHECK (DonGiaBan >= 0),
        ThanhTien AS (SoLuong * DonGiaBan) PERSISTED,
        TenDichVuLucDat NVARCHAR(100) NULL,
        PRIMARY KEY (MaHoaDon, MaDichVu)
    );

    -- 5. Chỉ mục cho lịch chiếu và lịch sử đặt vé
    CREATE NONCLUSTERED INDEX IX_LichChieu_MaPhong_ThoiGian
    ON dbo.LichChieu (MaPhong, ThoiGianBatDau)
    INCLUDE (ThoiGianKetThuc);

    CREATE NONCLUSTERED INDEX IX_LichChieu_MaPhim_ThoiGian
    ON dbo.LichChieu (MaPhim, ThoiGianBatDau);

    CREATE NONCLUSTERED INDEX IX_HoaDon_MaKH_NgayLap
    ON dbo.HoaDon (MaKH, NgayLap DESC);

    CREATE NONCLUSTERED INDEX IX_Ve_MaHoaDon
    ON dbo.Ve (MaHoaDon);

    -- 6. Kiểu bảng truyền danh sách ghế và dịch vụ vào thủ tục thanh toán
    -- sp_executesql tách từng định nghĩa thành một batch trong cùng giao dịch khởi tạo.
    -- Khóa chính loại trừ mã lặp trong mỗi danh sách. Ứng dụng gửi mã và số lượng, giá do thủ tục đọc lại.
    EXEC sys.sp_executesql N'CREATE TYPE dbo.DanhSachGheDat AS TABLE
    (
        MaGhe INT NOT NULL PRIMARY KEY
    );';

    EXEC sys.sp_executesql N'CREATE TYPE dbo.DanhSachDichVuDat AS TABLE
    (
        MaDichVu INT NOT NULL PRIMARY KEY,
        SoLuong INT NOT NULL
    );';

    -- 7. Kiểm tra lịch chiếu và bảo vệ các suất đã bán vé
    -- Suất đã hủy không giữ phòng. Các suất còn lại phải cách nhau ít nhất 15 phút.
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
            WHERE i.TrangThai <> N''Đã hủy''
                AND lc.TrangThai <> N''Đã hủy''
                AND i.ThoiGianBatDau < DATEADD(MINUTE, 15, lc.ThoiGianKetThuc)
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
                AND TrangThai <> N''Đã hủy''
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

    -- 8. Sơ đồ phòng, trạng thái ghế và kiểm tra ghế khi bán vé
    -- Hai màn sơ đồ dùng chung cách nhận biết ghế đôi qua ViTriDoi. Khi đặt vé, GheDAL nối thêm vé theo từng suất để biết chỗ đã bán.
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

    -- Hai khóa ngoại riêng chỉ đảm bảo ghế và suất tồn tại. Trigger còn đối chiếu xem chúng có thuộc cùng phòng hay không.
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

    -- So sánh phòng trước và sau cập nhật để ngăn việc chuyển một ghế đã có vé sang phòng khác.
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

    -- Kiểm tra toàn bộ các dòng vừa thêm trong inserted. Hai nửa phải cùng hóa đơn, suất, phòng và hàng, ở hai cột liền nhau.
    -- Phép trừ 3 cho ViTriDoi đổi phía 1 thành 2 và ngược lại. Vì vậy phải thêm hai vé trong cùng một lệnh INSERT.
    -- Nếu hợp lệ, lưu loại ghế lúc bán để việc đổi loại sau này không làm sai vé cũ.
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

    -- 9. Điểm thành viên và thanh toán
    -- Cộng tác động của hóa đơn mới rồi trừ tác động của bản cũ theo từng khách. Chỉ tính bản đã thanh toán có ghi số điểm cộng.
    -- Khi hoàn tiền, điểm đã dùng được trả lại và điểm đã tích từ đơn đó bị thu hồi.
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

    -- Giữ khóa khi kiểm tra suất, khách và vé để hai lượt thanh toán không cùng dùng một chỗ hoặc cùng tiêu một số dư điểm.
    -- Đối chiếu số dòng sau khi lấy giá để không bỏ sót ghế sai phòng hay món đã ngừng bán. Mỗi điểm đổi giảm 100 đồng,
    -- cứ đủ 10.000 đồng thực trả thì hóa đơn có mã khách hàng được tính một điểm.
    -- Hóa đơn, điểm, vé và món nằm trong cùng giao dịch. Nếu có lỗi, CATCH hoàn tác giao dịch còn mở và báo lại cho DAL.
    -- Khi DAL đã mở giao dịch ngoài, COMMIT ở đây chỉ giảm mức lồng. DAL còn đối chiếu tổng tiền và điểm trước khi chốt.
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
            DECLARE @TenPhimLucDat NVARCHAR(200);
            DECLARE @TenPhongLucDat NVARCHAR(50);
            DECLARE @MaHoaDon INT;
            DECLARE @GiaVeCoBan DECIMAL(18,2);
            DECLARE @TienVe DECIMAL(18,2);
            DECLARE @TienDichVu DECIMAL(18,2);
            DECLARE @TongTien DECIMAL(18,2);
            DECLARE @DiemCong INT = 0;

            -- 1. Kiểm tra suất chiếu
            SELECT
                @MaPhong = lc.MaPhong,
                @TenPhimLucDat = ph.TenPhim,
                @TenPhongLucDat = p.TenPhong,
                @GiaVeCoBan = lc.GiaVeCoBan
            FROM dbo.LichChieu lc WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.Phim ph WITH (HOLDLOCK)
                ON lc.MaPhim = ph.MaPhim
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
                TenDichVuLucDat NVARCHAR(100) NOT NULL,
                SoLuong INT,
                DonGiaBan DECIMAL(18,2)
            );

            INSERT INTO @DichVuMua
                (MaDichVu, TenDichVuLucDat, SoLuong, DonGiaBan)
            SELECT
                dv.MaDichVu,
                dv.TenDichVu,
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
                TenPhimLucDat,
                TenPhongLucDat,
                GiaVe
            )
            SELECT
                @MaLichChieu,
                MaGhe,
                @MaHoaDon,
                @TenPhimLucDat,
                @TenPhongLucDat,
                GiaVe
            FROM @VeMua;

            -- 11. Lưu dịch vụ mua kèm
            INSERT INTO dbo.ChiTietDichVu
            (
                MaHoaDon,
                MaDichVu,
                TenDichVuLucDat,
                SoLuong,
                DonGiaBan
            )
            SELECT
                @MaHoaDon,
                MaDichVu,
                TenDichVuLucDat,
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

    -- 10. Tài khoản quản trị và khách hàng mẫu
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
