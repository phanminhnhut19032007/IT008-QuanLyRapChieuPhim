
CREATE DATABASE CinemaDB;
GO
USE CinemaDB;
GO

-- 1. Bảng Tài khoản đăng nhập
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhauHash VARCHAR(256) NOT NULL,
    Quyen NVARCHAR(20) NOT NULL CHECK (Quyen IN (N'Admin', N'KhachHang')),
    TrangThai BIT NOT NULL DEFAULT 1 -- 1: Hoạt động, 0: Khóa
);


-- 2. Bảng Khách hàng   
CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NULL,
    SoDienThoai VARCHAR(15) NOT NULL UNIQUE,
    Email VARCHAR(100),
    DiemTichLuy INT NOT NULL DEFAULT 0 CHECK (DiemTichLuy >= 0),
    TrangThai BIT NOT NULL DEFAULT 1,
    TenDangNhap VARCHAR(50) UNIQUE FOREIGN KEY
        REFERENCES TaiKhoan(TenDangNhap) ON DELETE CASCADE
);



-- 3. Bảng Thể loại phim
CREATE TABLE TheLoai (
    MaTheLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenTheLoai NVARCHAR(100) NOT NULL UNIQUE
);

-- 4. Bảng Phim 
CREATE TABLE Phim (
    MaPhim VARCHAR (1,1) PRIMARY KEY,
    TenPhim NVARCHAR(200) NOT NULL,
    ThoiLuong INT NOT NULL CHECK (ThoiLuong > 0),
    TheLoai NVARCHAR(500) NOT NULL,
    DoTuoi NVARCHAR(500) NOT NULL,
    NGKhoiCHieu Date NOT NULL,
    NgayKhoiChieu DATE NOT NULL,
    Poster NVARCHAR(500),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang chiếu' -- Đang chiếu / Ngừng chiếu
);

-- 5. Bảng trung gian Phim_TheLoai (Quan hệ N-N)
CREATE TABLE Phim_TheLoai (
    MaPhim INT NOT NULL FOREIGN KEY REFERENCES Phim(MaPhim) ON DELETE CASCADE,
    MaTheLoai INT NOT NULL FOREIGN KEY REFERENCES TheLoai(MaTheLoai) ON DELETE CASCADE,
    PRIMARY KEY (MaPhim, MaTheLoai)
);

-- 6. Bảng Phòng chiếu (Bỏ TongSoGhe để tránh dư thừa dữ liệu)
CREATE TABLE PhongChieu (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong NVARCHAR(50) NOT NULL UNIQUE,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động' -- Hoạt động / Bảo trì
);

-- 7. Bảng Ghế từng phòng
CREATE TABLE Ghe (
    MaGhe INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong INT NOT NULL FOREIGN KEY REFERENCES PhongChieu(MaPhong) ON DELETE CASCADE,
    TenGhe VARCHAR(10) NOT NULL,
    LoaiGhe NVARCHAR(20) NOT NULL DEFAULT N'Thường' CHECK (LoaiGhe IN (N'Thường', N'VIP')),
    PhuThu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (PhuThu >= 0),
    CONSTRAINT UQ_Phong_TenGhe UNIQUE (MaPhong, TenGhe)
);

-- 8. Bảng Lịch chiếu (Suất chiếu)
CREATE TABLE LichChieu (
    MaLichChieu INT IDENTITY(1,1) PRIMARY KEY,
    MaPhim INT NOT NULL FOREIGN KEY REFERENCES Phim(MaPhim),
    MaPhong INT NOT NULL FOREIGN KEY REFERENCES PhongChieu(MaPhong),
    ThoiGianBatDau DATETIME NOT NULL,
    ThoiGianKetThuc DATETIME NOT NULL,
    GiaVeCoBan DECIMAL(18,2) NOT NULL CHECK (GiaVeCoBan > 0),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Sắp chiếu',
    CONSTRAINT CHK_ThoiGianChieu CHECK (ThoiGianKetThuc > ThoiGianBatDau)
);

-- 9. Bảng Dịch vụ (Bắp & Nước)
CREATE TABLE DichVu (
    MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    HinhAnh NVARCHAR(500),
    TrangThai BIT NOT NULL DEFAULT 1 -- 1: Đang bán, 0: Ngừng bán
);

-- 10. Bảng Hóa đơn đặt vé & dịch vụ
CREATE TABLE HoaDon (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    MaKH INT NULL FOREIGN KEY REFERENCES KhachHang(MaKH),
    TienVe DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienVe >= 0),
    TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    PhuongThucThanhToan NVARCHAR(50) DEFAULT N'Tiền mặt / QR',
    TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Đã thanh toán'
);

-- 11. Bảng Vé xem phim đã đặt
CREATE TABLE Ve (
    MaVe INT IDENTITY(1,1) PRIMARY KEY,
    MaLichChieu INT NOT NULL FOREIGN KEY REFERENCES LichChieu(MaLichChieu),
    MaGhe INT NOT NULL FOREIGN KEY REFERENCES Ghe(MaGhe),
    MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    GiaVe DECIMAL(18,2) NOT NULL CHECK (GiaVe >= 0),
    CONSTRAINT UQ_SuatChieu_Ghe UNIQUE (MaLichChieu, MaGhe) -- Chống đặt trùng ghế trong 1 suất
);

-- 12. Bảng Chi tiết dịch vụ (Bắp nước mua kèm hóa đơn)
CREATE TABLE ChiTietDichVu (
    MaHoaDon INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    MaDichVu INT NOT NULL FOREIGN KEY REFERENCES DichVu(MaDichVu),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaBan DECIMAL(18,2) NOT NULL CHECK (DonGiaBan >= 0),
    ThanhTien AS (SoLuong * DonGiaBan) PERSISTED,
    PRIMARY KEY (MaHoaDon, MaDichVu)
);
GO

-- Thêm sẵn 1 tài khoản Admin và 1 tài khoản Khách hàng mẫu để test Đăng nhập ở Tuần 3
-- Mật khẩu mặc định '123456' (băm SHA-256: 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92)
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, Quyen, TrangThai) VALUES
('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin', 1),
('khachhang1', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1);

INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiemTichLuy, TenDangNhap) VALUES
(N'Nguyễn Văn Khách', '0901234567', 'khach1@gmail.com', 100, 'khachhang1');
GO


GO

-- 13. Trigger chống trùng lịch chiếu
-- Đảm bảo có ít nhất 15 phút dọn phòng

CREATE OR ALTER TRIGGER dbo.trg_ChongTrungLichChieu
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
  BEGIN
    ;THROW 50001,
        N'Lịch chiếu bị trùng hoặc không đủ thời gian dọn phòng!', 1;
END
END
GO


-- 14. Stored Procedure kiểm tra trùng lịch chiếu

CREATE OR ALTER PROCEDURE dbo.usp_KiemTraTrungLichChieu
    @MaPhong INT,
    @ThoiGianBatDau DATETIME,
    @ThoiGianKetThuc DATETIME,
    @MaLichChieu INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @ThoiGianKetThuc <= @ThoiGianBatDau
        THROW 50002, N'Thời gian chiếu không hợp lệ!', 1;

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
END;
GO

USE CinemaDB;
GO

-- 1. Kiểm tra kiểu dữ liệu thực tế của cột MaPhim trong bảng Phim (để tham chiếu)
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Phim' AND COLUMN_NAME = 'MaPhim';
GO

-- 2. Tự động tạo bảng SUATCHIEU khớp 100% kiểu dữ liệu với dbo.Phim(MaPhim)
DECLARE @MaPhimType NVARCHAR(100);

SELECT @MaPhimType = 
    DATA_TYPE + 
    CASE 
        WHEN CHARACTER_MAXIMUM_LENGTH = -1 THEN '(MAX)'
        WHEN CHARACTER_MAXIMUM_LENGTH IS NOT NULL THEN '(' + CAST(CHARACTER_MAXIMUM_LENGTH AS VARCHAR(10)) + ')'
        ELSE ''
    END
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Phim' AND COLUMN_NAME = 'MaPhim';

IF OBJECT_ID('dbo.SUATCHIEU', 'U') IS NULL
BEGIN
    DECLARE @SqlCreate NVARCHAR(MAX) = N'
    CREATE TABLE dbo.SUATCHIEU (
        MaSuat VARCHAR(20) PRIMARY KEY,
        MaPhim ' + @MaPhimType + N' NOT NULL,
        MaPhong VARCHAR(20) NOT NULL,
        NgayChieu DATE NOT NULL,
        GioBatDau TIME(0) NOT NULL,
        GioKetThuc TIME(0) NOT NULL,
        GiaVe DECIMAL(18, 0) NOT NULL DEFAULT 75000,

        CONSTRAINT FK_SUATCHIEU_PHIM FOREIGN KEY (MaPhim) REFERENCES dbo.Phim(MaPhim),
        CONSTRAINT FK_SUATCHIEU_PHONG FOREIGN KEY (MaPhong) REFERENCES dbo.PHONGCHIEU(MaPhong),
        CONSTRAINT CK_SUATCHIEU_GIO CHECK (GioKetThuc > GioBatDau)
    );';
    EXEC sp_executesql @SqlCreate;
END
GO

-- 3. Thêm dữ liệu mẫu suất chiếu
INSERT INTO dbo.SUATCHIEU (MaSuat, MaPhim, MaPhong, NgayChieu, GioBatDau, GioKetThuc, GiaVe)
VALUES
('SC01', 'M01', 'P01', '2026-12-08', '10:40:00', '13:00:00', 75000),
('SC02', 'M01', 'P01', '2026-12-08', '13:20:00', '15:40:00', 75000),
('SC03', 'M01', 'P01', '2026-12-08', '16:00:00', '18:20:00', 85000),
('SC04', 'M01', 'P01', '2026-12-08', '20:30:00', '22:50:00', 90000),
('SC05', 'M01', 'P03', '2026-12-08', '19:00:00', '21:20:00', 120000),

('SC06', 'M01', 'P01', '2026-12-09', '09:30:00', '11:50:00', 75000),
('SC07', 'M01', 'P01', '2026-12-09', '14:15:00', '16:35:00', 75000),
('SC08', 'M01', 'P02', '2026-12-09', '18:45:00', '21:05:00', 95000),

('SC09', 'M02', 'P02', '2026-12-08', '09:00:00', '11:04:00', 70000),
('SC10', 'M02', 'P02', '2026-12-08', '14:00:00', '16:04:00', 70000),
('SC11', 'M02', 'P02', '2026-12-09', '10:15:00', '12:19:00', 70000),

('SC12', 'M03', 'P03', '2026-12-08', '15:30:00', '17:53:00', 110000),
('SC13', 'M03', 'P01', '2026-12-09', '20:00:00', '22:23:00', 90000);
GO

-- 4. Kiểm tra dữ liệu đã thêm
SELECT sc.MaSuat, p.TenPhim, pc.TenPhong, sc.NgayChieu, sc.GioBatDau, sc.GioKetThuc, sc.GiaVe
FROM dbo.SUATCHIEU sc
JOIN dbo.Phim p ON sc.MaPhim = p.MaPhim
JOIN dbo.PHONGCHIEU pc ON sc.MaPhong = pc.MaPhong
ORDER BY sc.NgayChieu, sc.GioBatDau;
GO