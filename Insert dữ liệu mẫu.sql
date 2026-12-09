USE CinemaDB;
GO

-- 1. Thêm 1 tài khoản Admin & 5 tài khoản Khách hàng (Mật khẩu: 123456)
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, Quyen, TrangThai)
SELECT v.TenDangNhap, v.MatKhauHash, v.Quyen, v.TrangThai
FROM (VALUES
    ('admin2',      '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin',     1),
    ('nhannguyen',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1),
    ('baokha',      '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1),
    ('dailoi',      '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1),
    ('minhanh',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 1),
    ('khachkhoa',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'KhachHang', 0) -- Tài khoản bị khóa
) AS v(TenDangNhap, MatKhauHash, Quyen, TrangThai)
WHERE NOT EXISTS (SELECT 1 FROM TaiKhoan t WHERE t.TenDangNhap = v.TenDangNhap);
GO

-- 2. Thêm 5 Khách hàng tương ứng kèm điểm tích lũy
INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiemTichLuy, TenDangNhap)
SELECT v.HoTen, v.SoDienThoai, v.Email, v.DiemTichLuy, v.TenDangNhap
FROM (VALUES
    (N'Nguyễn Trọng Nhân', '0911223344', 'nhan.nt@gm.uit.edu.vn', 250, 'nhannguyen'),
    (N'Hoàng Bảo Kha',     '0922334455', 'kha.hb@gm.uit.edu.vn',  120, 'baokha'),
    (N'Lê Đại Lợi',        '0933445566', 'loi.ld@gm.uit.edu.vn',  300, 'dailoi'),
    (N'Trần Minh Anh',     '0944556677', 'minhanh@gmail.com',      50, 'minhanh'),
    (N'Phạm Văn Khóa',     '0955667788', 'khoa.pv@gmail.com',       0, 'khachkhoa')
) AS v(HoTen, SoDienThoai, Email, DiemTichLuy, TenDangNhap)
WHERE NOT EXISTS (SELECT 1 FROM KhachHang k WHERE k.TenDangNhap = v.TenDangNhap);
GO

-- 3. Thêm 5 Hóa đơn mẫu (đủ trạng thái & khách vãng lai để test Thống kê)
DECLARE @KH1 INT = (SELECT MaKH FROM KhachHang WHERE TenDangNhap = 'nhannguyen');
DECLARE @KH2 INT = (SELECT MaKH FROM KhachHang WHERE TenDangNhap = 'baokha');
DECLARE @KH3 INT = (SELECT MaKH FROM KhachHang WHERE TenDangNhap = 'dailoi');
DECLARE @KH4 INT = (SELECT MaKH FROM KhachHang WHERE TenDangNhap = 'minhanh');

INSERT INTO HoaDon (NgayLap, MaKH, TienVe, TienDichVu, GiamGia, TongTien, PhuongThucThanhToan, TrangThaiThanhToan)
SELECT mau.NgayLap, mau.MaKH, mau.TienVe, mau.TienDichVu, mau.GiamGia, mau.TongTien, mau.PhuongThucThanhToan, mau.TrangThaiThanhToan
FROM (VALUES
    (CONVERT(datetime2, '2026-10-25 19:00:00'), @KH1, 180000, 75000, 15000, 240000, N'Chuyển khoản QR', N'Đã thanh toán'),
    (CONVERT(datetime2, '2026-10-27 20:30:00'), @KH2, 270000, 110000, 20000, 360000, N'Ví MoMo', N'Đã thanh toán'),
    (CONVERT(datetime2, '2026-10-29 14:15:00'), @KH3, 160000, 45000, 0, 205000, N'Tiền mặt', N'Đã thanh toán'),
    (CONVERT(datetime2, '2026-10-30 18:00:00'), @KH4, 90000, 0, 0, 90000, N'Chuyển khoản QR', N'Chờ thanh toán'),
    (CONVERT(datetime2, '2026-10-31 10:00:00'), NULL, 170000, 60000, 0, 230000, N'Tiền mặt', N'Đã thanh toán')
) AS mau(NgayLap, MaKH, TienVe, TienDichVu, GiamGia, TongTien, PhuongThucThanhToan, TrangThaiThanhToan)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.HoaDon AS hd
    WHERE hd.NgayLap = mau.NgayLap
        AND ISNULL(hd.MaKH, -1) = ISNULL(mau.MaKH, -1)
        AND hd.TienVe = mau.TienVe
        AND hd.TrangThaiThanhToan = mau.TrangThaiThanhToan
);

-- Thêm doanh thu đã thanh toán ở các tháng còn lại để biểu đồ theo tháng có nhiều cột.
INSERT INTO dbo.HoaDon (NgayLap, MaKH, TienVe, TienDichVu, GiamGia, TongTien, PhuongThucThanhToan, TrangThaiThanhToan)
SELECT mau.NgayLap, mau.MaKH, mau.TienVe, 0, 0, mau.TienVe, N'Tiền mặt', N'Đã thanh toán'
FROM (VALUES
    (CONVERT(datetime2, '2026-01-15 19:00:00'), @KH1, 120000),
    (CONVERT(datetime2, '2026-02-15 19:00:00'), @KH2, 150000),
    (CONVERT(datetime2, '2026-03-15 19:00:00'), @KH3, 135000),
    (CONVERT(datetime2, '2026-04-15 19:00:00'), @KH4, 180000),
    (CONVERT(datetime2, '2026-05-15 19:00:00'), @KH1, 125000),
    (CONVERT(datetime2, '2026-06-15 19:00:00'), @KH2, 160000),
    (CONVERT(datetime2, '2026-07-15 19:00:00'), @KH3, 140000),
    (CONVERT(datetime2, '2026-08-15 19:00:00'), @KH4, 175000),
    (CONVERT(datetime2, '2026-09-15 19:00:00'), @KH1, 155000),
    (CONVERT(datetime2, '2026-11-15 19:00:00'), @KH2, 190000),
    (CONVERT(datetime2, '2026-12-05 19:00:00'), @KH3, 165000)
) AS mau(NgayLap, MaKH, TienVe)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.HoaDon AS hd
    WHERE hd.NgayLap = mau.NgayLap
        AND hd.MaKH = mau.MaKH
        AND hd.TienVe = mau.TienVe
        AND hd.TrangThaiThanhToan = N'Đã thanh toán'
);
GO

-- 4. Gắn vé mẫu vào các hóa đơn đã thanh toán để frmThongKe có dữ liệu thống kê.
-- Cần có ít nhất một lịch chiếu và các ghế tương ứng được tạo trước đó.
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @SoHoaDonCanThem INT;
    DECLARE @SoGheTrong INT;

    SELECT @SoHoaDonCanThem = COUNT(*)
    FROM dbo.HoaDon AS hd
    WHERE hd.NgayLap >= '2026-01-01'
        AND hd.NgayLap < '2027-01-01'
        AND hd.TrangThaiThanhToan = N'Đã thanh toán'
        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ve AS v
            WHERE v.MaHoaDon = hd.MaHoaDon
        );

    SELECT @SoGheTrong = COUNT(*)
    FROM dbo.LichChieu AS lc
    CROSS JOIN dbo.Ghe AS g
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Ve AS v
        WHERE v.MaGhe = g.MaGhe
            AND v.MaLichChieu = lc.MaLichChieu
    );

    IF @SoGheTrong < @SoHoaDonCanThem
        THROW 50002, N'Không đủ cặp lịch chiếu/ghế trống để tạo vé mẫu.', 1;

    ;WITH HoaDonMau AS
    (
        SELECT
            hd.MaHoaDon,
            hd.TienVe,
            ROW_NUMBER() OVER (ORDER BY hd.NgayLap, hd.MaHoaDon) AS STT
        FROM dbo.HoaDon AS hd
        WHERE hd.NgayLap >= '2026-01-01'
            AND hd.NgayLap < '2027-01-01'
            AND hd.TrangThaiThanhToan = N'Đã thanh toán'
            AND NOT EXISTS
            (
                SELECT 1
                FROM dbo.Ve AS v
                WHERE v.MaHoaDon = hd.MaHoaDon
            )
    ),
    GheTrong AS
    (
        SELECT
            lc.MaLichChieu,
            g.MaGhe,
            ROW_NUMBER() OVER (ORDER BY lc.ThoiGianBatDau, lc.MaLichChieu, g.MaGhe) AS STT
        FROM dbo.LichChieu AS lc
        CROSS JOIN dbo.Ghe AS g
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ve AS v
            WHERE v.MaGhe = g.MaGhe
                AND v.MaLichChieu = lc.MaLichChieu
        )
    )
    INSERT INTO dbo.Ve (MaGhe, MaLichChieu, MaHoaDon, GiaVe)
    SELECT gt.MaGhe, gt.MaLichChieu, hm.MaHoaDon, hm.TienVe
    FROM HoaDonMau AS hm
    INNER JOIN GheTrong AS gt ON gt.STT = hm.STT;

    COMMIT TRANSACTION;
    PRINT N'Đã tạo vé cho các hóa đơn mẫu đã thanh toán.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
