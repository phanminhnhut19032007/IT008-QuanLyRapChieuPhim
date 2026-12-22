-- 02 • Dữ liệu mẫu tùy chọn cho CinemaDB, chỉ dùng để thử nghiệm.
-- Chạy sau 01_CreateDatabase.sql hoặc trên database đã nâng cấp bằng 03.
-- Trên Azure SQL, kết nối trực tiếp tới CinemaDB trước khi chạy.
-- Chạy lại để bổ sung các suất chưa trùng cho hai ngày tới theo giờ Việt Nam.
-- Giữ nguyên tài khoản, điểm, poster và sơ đồ ghế đã thiết lập.

USE [CinemaDB];

-- Dùng cửa sổ truy vấn riêng để không ảnh hưởng đến giao dịch đang mở.
IF @@TRANCOUNT <> 0
BEGIN
    RAISERROR(N'Hãy chạy script trong cửa sổ không có giao dịch đang mở.', 16, 1);
    RETURN;
END;
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @HomNay DATE = CONVERT(DATE, DATEADD(HOUR, 7, GETUTCDATE()));

    -- 1. THỂ LOẠI: bổ sung nếu tên thể loại chưa tồn tại.
    DECLARE @TheLoaiMau TABLE (TenTheLoai NVARCHAR(100) PRIMARY KEY);
    INSERT INTO @TheLoaiMau VALUES
        (N'Hành động'), (N'Hài'), (N'Tình cảm'),
        (N'Hoạt hình'), (N'Kinh dị'), (N'Khoa học viễn tưởng');

    INSERT INTO dbo.TheLoai (TenTheLoai)
    SELECT m.TenTheLoai
    FROM @TheLoaiMau m
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.TheLoai t WHERE t.TenTheLoai = m.TenTheLoai
    );

    -- 2. PHIM: tên phim giả lập, có tiền tố DEMO để dễ nhận biết.
    -- Đường dẫn tương đối trong src/App/Images/Posters.
    DECLARE @PhimMau TABLE (
        STT INT PRIMARY KEY,
        TenPhim NVARCHAR(200) NOT NULL UNIQUE,
        ThoiLuong INT NOT NULL,
        TheLoai1 NVARCHAR(100) NOT NULL,
        TheLoai2 NVARCHAR(100) NULL,
        Poster NVARCHAR(500) NOT NULL
    );
    INSERT INTO @PhimMau VALUES
        (1, N'DEMO - Mật mã thành phố', 120, N'Hành động', N'Khoa học viễn tưởng', N'M01.jpeg'),
        (2, N'DEMO - Chuyến xe mùa hè', 105, N'Hài', N'Tình cảm', N'M02.jpeg'),
        (3, N'DEMO - Hành tinh xanh', 130, N'Khoa học viễn tưởng', N'Hành động', N'M03.jpeg'),
        (4, N'DEMO - Vương quốc mây',  95, N'Hoạt hình', N'Hài', N'M04.jpeg'),
        (5, N'DEMO - Căn phòng bí ẩn', 110, N'Kinh dị', NULL, N'M05.jpeg'),
        (6, N'DEMO - Gặp nhau ngày mưa', 115, N'Tình cảm', NULL, N'M06.jpeg'),
        (7, N'DEMO - Cuộc đua ánh sáng', 140, N'Hành động', NULL, N'M07.jpeg'),
        (8, N'DEMO - Người bạn tí hon', 90, N'Hoạt hình', N'Hài', N'M08.jpeg'),
        (9, N'DEMO - Bóng tối cuối phố', 100, N'Kinh dị', NULL, N'U01.jpg'),
        (10, N'DEMO - Ngày mai rực rỡ', 125, N'Tình cảm', N'Hài', N'U02.jpeg');

    -- TenPhim không có UNIQUE trong schema gốc. Dừng lại nếu
    -- tên demo đã bị trùng nhiều dòng để tránh liên kết sai phim.
    IF EXISTS (
        SELECT p.TenPhim
        FROM dbo.Phim p JOIN @PhimMau m ON p.TenPhim = m.TenPhim
        GROUP BY p.TenPhim HAVING COUNT(*) > 1
    )
    BEGIN
        ;THROW 50031, N'Tên phim Demo bị trùng. Hãy kiểm tra bảng Phim!', 1;
    END;

    INSERT INTO dbo.Phim (TenPhim, ThoiLuong, NgayKhoiChieu, Poster, TrangThai)
    SELECT m.TenPhim, m.ThoiLuong,
           DATEADD(DAY, -m.STT, @HomNay), m.Poster, N'Đang chiếu'
    FROM @PhimMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Phim p WHERE p.TenPhim = m.TenPhim);

    -- Bổ sung poster còn thiếu cho phim demo cũ, giữ ảnh đã thay thủ công.
    UPDATE p SET Poster = m.Poster
    FROM dbo.Phim p
    JOIN @PhimMau m ON m.TenPhim = p.TenPhim
    WHERE NULLIF(LTRIM(RTRIM(p.Poster)), N'') IS NULL;

    -- 3. PHIM_THELOAI: liên kết N-N bằng mã thật trong database.
    INSERT INTO dbo.Phim_TheLoai (MaPhim, MaTheLoai)
    SELECT p.MaPhim, t.MaTheLoai
    FROM @PhimMau m
    JOIN dbo.Phim p ON p.TenPhim = m.TenPhim
    CROSS APPLY (VALUES (m.TheLoai1), (m.TheLoai2)) AS x(TenTheLoai)
    JOIN dbo.TheLoai t ON t.TenTheLoai = x.TenTheLoai
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Phim_TheLoai pt
        WHERE pt.MaPhim = p.MaPhim AND pt.MaTheLoai = t.MaTheLoai
    );

    -- 4. PHÒNG CHIẾU: tạo 4 phòng, không gán MaPhong cố định.
    DECLARE @PhongMau TABLE (STT INT PRIMARY KEY, TenPhong NVARCHAR(50) UNIQUE);
    INSERT INTO @PhongMau VALUES
        (1, N'DEMO - Phòng 01'), (2, N'DEMO - Phòng 02'),
        (3, N'DEMO - Phòng 03'), (4, N'DEMO - Phòng 04');

    INSERT INTO dbo.PhongChieu (TenPhong, TrangThai)
    SELECT m.TenPhong, N'Hoạt động'
    FROM @PhongMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PhongChieu p WHERE p.TenPhong = m.TenPhong);

    -- 5. GHẾ: 6 hàng A-F, mỗi hàng 10 ghế, E/F là VIP.
    -- CROSS JOIN tạo 6 x 10 = 60 ghế cho mỗi phòng.
    -- Ghế thường phụ thu 0, ghế VIP phụ thu 20.000 đồng.
    INSERT INTO dbo.Ghe (MaPhong, TenGhe, LoaiGhe, PhuThu)
    SELECT p.MaPhong, h.KyTu + RIGHT('0' + CONVERT(VARCHAR(2), s.SoGhe), 2),
           CASE WHEN h.KyTu IN ('E', 'F') THEN N'VIP' ELSE N'Thường' END,
           CASE WHEN h.KyTu IN ('E', 'F') THEN 20000 ELSE 0 END
    FROM @PhongMau m
    JOIN dbo.PhongChieu p ON p.TenPhong = m.TenPhong
    CROSS JOIN (VALUES ('A'), ('B'), ('C'), ('D'), ('E'), ('F')) h(KyTu)
    CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) s(SoGhe)
    -- Chỉ tạo ghế cho phòng trống để tránh lấp lại các chỗ đã bỏ khi sửa sơ đồ.
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Ghe g WHERE g.MaPhong = p.MaPhong);

    -- 6. LỊCH CHIẾU: 4 phòng x 3 suất x 2 ngày = 24 suất.
    -- Bắt đầu từ ngày mai theo giờ Việt Nam.
    -- Mỗi phòng chiếu lúc 09:00, 13:00, 17:00.
    -- Thời gian kết thúc tính theo thời lượng phim thực tế.
    DECLARE @NgayBatDau DATE = DATEADD(DAY, 1, @HomNay);

    ;WITH LichMau AS (
        SELECT p.MaPhong, f.MaPhim,
               DATEADD(MINUTE, k.PhutBatDau,
                   CAST(DATEADD(DAY, n.SoNgay, @NgayBatDau) AS DATETIME)) AS BatDau,
               f.ThoiLuong,
               CAST(70000 + (k.STT - 1) * 10000 AS DECIMAL(18,2)) AS GiaVe
        FROM @PhongMau m
        JOIN dbo.PhongChieu p ON p.TenPhong = m.TenPhong
        CROSS JOIN (VALUES (0), (1)) n(SoNgay)
        CROSS JOIN (VALUES (1,540), (2,780), (3,1020)) k(STT, PhutBatDau)
        JOIN @PhimMau pm ON pm.STT = ((m.STT - 1) * 3 + k.STT - 1) % 10 + 1
        JOIN dbo.Phim f ON f.TenPhim = pm.TenPhim
        WHERE p.TrangThai = N'Hoạt động' AND f.TrangThai = N'Đang chiếu'
    )
    INSERT INTO dbo.LichChieu
        (MaPhim, MaPhong, ThoiGianBatDau, ThoiGianKetThuc, GiaVeCoBan, TrangThai)
    SELECT m.MaPhim, m.MaPhong, m.BatDau,
           DATEADD(MINUTE, m.ThoiLuong, m.BatDau), m.GiaVe, N'Sắp chiếu'
    FROM LichMau m
    -- Bỏ qua lịch đã có hoặc lịch xung đột khoảng dọn phòng 15 phút.
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.LichChieu lc
        WHERE lc.MaPhong = m.MaPhong
          AND m.BatDau < DATEADD(MINUTE, 15, lc.ThoiGianKetThuc)
          AND lc.ThoiGianBatDau < DATEADD(MINUTE, m.ThoiLuong + 15, m.BatDau)
    );

    -- 7. DỊCH VỤ: 10 loại bắp, nước và combo. HinhAnh để NULL.
    DECLARE @DichVuMau TABLE (TenDichVu NVARCHAR(100) PRIMARY KEY, DonGia DECIMAL(18,2));
    INSERT INTO @DichVuMau VALUES
        (N'DEMO - Bắp ngọt nhỏ', 35000), (N'DEMO - Bắp ngọt lớn', 50000),
        (N'DEMO - Bắp phô mai', 55000), (N'DEMO - Coca Cola', 25000),
        (N'DEMO - Pepsi', 25000), (N'DEMO - Nước suối', 15000),
        (N'DEMO - Trà đào', 35000), (N'DEMO - Combo 1 người', 65000),
        (N'DEMO - Combo 2 người', 110000), (N'DEMO - Combo gia đình', 180000);

    INSERT INTO dbo.DichVu (TenDichVu, DonGia, HinhAnh, TrangThai)
    SELECT m.TenDichVu, m.DonGia, NULL, 1
    FROM @DichVuMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.DichVu d WHERE d.TenDichVu = m.TenDichVu);

    -- 8. TÀI KHOẢN/KHÁCH HÀNG: thêm 4 khách hàng giả lập.
    -- Không ghi đè mật khẩu/điểm của tài khoản đã tồn tại.
    DECLARE @Hash VARCHAR(64) = LOWER(CONVERT(VARCHAR(64),
        HASHBYTES('SHA2_256', CAST('123456' AS VARCHAR(6))), 2));

    DECLARE @KhachMau TABLE (
        TenDangNhap VARCHAR(50) PRIMARY KEY, HoTen NVARCHAR(100),
        NgaySinh DATE, SoDienThoai VARCHAR(15) UNIQUE, Email VARCHAR(100)
    );
    INSERT INTO @KhachMau VALUES
        ('demo_kh02', N'Khách hàng Demo 02', '20030115', '0900001002', 'demo02@example.invalid'),
        ('demo_kh03', N'Khách hàng Demo 03', '20040720', '0900001003', 'demo03@example.invalid'),
        ('demo_kh04', N'Khách hàng Demo 04', '20050912', '0900001004', 'demo04@example.invalid'),
        ('demo_kh05', N'Khách hàng Demo 05', '20060228', '0900001005', 'demo05@example.invalid');

    -- Nếu tên đăng nhập demo đang thuộc quyền khác, dừng lại.
    IF EXISTS (
        SELECT 1 FROM @KhachMau m JOIN dbo.TaiKhoan t ON t.TenDangNhap = m.TenDangNhap
        WHERE t.Quyen <> N'KhachHang'
    )
    BEGIN
        ;THROW 50032, N'Tên tài khoản Demo đang được sử dụng với quyền khác!', 1;
    END;

    -- Không chiếm số điện thoại của khách hàng khác.
    IF EXISTS (
        SELECT 1 FROM @KhachMau m JOIN dbo.KhachHang kh ON kh.SoDienThoai = m.SoDienThoai
        WHERE ISNULL(kh.TenDangNhap, '') <> m.TenDangNhap
    )
    BEGIN
        ;THROW 50033, N'Số điện thoại Demo đã được sử dụng!', 1;
    END;

    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, Quyen, TrangThai)
    SELECT m.TenDangNhap, @Hash, N'KhachHang', 1
    FROM @KhachMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.TenDangNhap = m.TenDangNhap);

    INSERT INTO dbo.KhachHang
        (HoTen, NgaySinh, SoDienThoai, Email, DiemTichLuy, TrangThai, TenDangNhap)
    SELECT m.HoTen, m.NgaySinh, m.SoDienThoai, m.Email, 0, 1, m.TenDangNhap
    FROM @KhachMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.KhachHang kh WHERE kh.TenDangNhap = m.TenDangNhap);

    -- Để ứng dụng tạo hóa đơn và vé khi thử đặt chỗ.
    COMMIT TRANSACTION;

    SELECT N'Đã bổ sung dữ liệu Demo thành công!' AS KetQua;

    -- Thống kê dữ liệu Demo (bao gồm các mục đã có từ lần chạy trước).
    SELECT N'Thể loại' AS NoiDung, COUNT(*) AS SoLuong
    FROM dbo.TheLoai t JOIN @TheLoaiMau m ON m.TenTheLoai = t.TenTheLoai
    UNION ALL
    SELECT N'Phim', COUNT(*) FROM dbo.Phim p JOIN @PhimMau m ON m.TenPhim = p.TenPhim
    UNION ALL
    SELECT N'Phòng chiếu', COUNT(*) FROM dbo.PhongChieu p JOIN @PhongMau m ON m.TenPhong = p.TenPhong
    UNION ALL
    SELECT N'Ghế thường', COUNT(*) FROM dbo.Ghe g JOIN dbo.PhongChieu p ON p.MaPhong = g.MaPhong
        JOIN @PhongMau m ON m.TenPhong = p.TenPhong WHERE g.LoaiGhe = N'Thường'
    UNION ALL
    SELECT N'Ghế VIP', COUNT(*) FROM dbo.Ghe g JOIN dbo.PhongChieu p ON p.MaPhong = g.MaPhong
        JOIN @PhongMau m ON m.TenPhong = p.TenPhong WHERE g.LoaiGhe = N'VIP'
    UNION ALL
    SELECT N'Suất chiếu (2 ngày Demo)', COUNT(*) FROM dbo.LichChieu lc
        JOIN dbo.PhongChieu p ON p.MaPhong = lc.MaPhong JOIN @PhongMau m ON m.TenPhong = p.TenPhong
        WHERE lc.ThoiGianBatDau >= @NgayBatDau AND lc.ThoiGianBatDau < DATEADD(DAY, 2, @NgayBatDau)
    UNION ALL
    SELECT N'Dịch vụ', COUNT(*) FROM dbo.DichVu d JOIN @DichVuMau m ON m.TenDichVu = d.TenDichVu
    UNION ALL
    SELECT N'Khách hàng Demo mới', COUNT(*) FROM dbo.KhachHang kh JOIN @KhachMau m ON m.TenDangNhap = kh.TenDangNhap;

    SELECT p.MaPhong, p.TenPhong, COUNT(g.MaGhe) AS SoLuongGhe
    FROM dbo.PhongChieu p JOIN @PhongMau m ON m.TenPhong = p.TenPhong
    LEFT JOIN dbo.Ghe g ON g.MaPhong = p.MaPhong
    GROUP BY p.MaPhong, p.TenPhong ORDER BY p.TenPhong;

    SELECT @NgayBatDau AS NgayBatDauDemo, @@TRANCOUNT AS SoTransaction;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
