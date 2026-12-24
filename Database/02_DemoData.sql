-- 02 • Dữ liệu mẫu cho CinemaDB. Cài mới thì chạy sau 01_CreateDatabase.sql.
-- Với CinemaDB đã có đủ các cột phim, chạy thẳng file này trong SSMS.
-- Cập nhật tại chỗ 10 phim mẫu cũ theo tên và poster, giữ MaPhim và các vé.
-- Các trường thông tin phim, trailer và liên kết thể loại mẫu sẽ được đồng bộ lại.
-- Giữ trạng thái phim đã có. Phim mới dùng trạng thái Đang chiếu để thử đặt vé.
-- Giữ thời lượng phim đang có suất chiếu dở hoặc suất tương lai đã bán vé.
-- Lịch chiếu mô phỏng hai ngày tới theo giờ Việt Nam, độc lập với ngày công chiếu.
-- Trên Azure SQL, kết nối trực tiếp tới CinemaDB trước khi chạy.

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

    -- 1. DANH MỤC PHIM. Poster nằm trong src/App/Images/Posters.
    -- Ngày khởi chiếu theo định dạng yyyyMMdd, ưu tiên ngày ra rạp chính thức.
    -- M02 dùng bản Nhật 1982, trailer tổng hợp từ 02:57. M08 là My Love (2021).
    -- Quy ước để demo: M02 loại phổ thông tại Nhật -> P, M08 PG-13 trên iQIYI -> T13.
    -- TenCu và SoPhutCu chỉ dùng để nhận diện dữ liệu của bản demo trước.
    DECLARE @PhimMau TABLE (
        STT INT PRIMARY KEY,
        TenCu NVARCHAR(200) NOT NULL UNIQUE,
        SoPhutCu INT NOT NULL,
        TenPhim NVARCHAR(200) NOT NULL UNIQUE,
        ThoiLuong INT NOT NULL,
        NgayKhoiChieu DATE NOT NULL,
        QuocGia NVARCHAR(50) NOT NULL,
        DoTuoi VARCHAR(10) NOT NULL,
        TheLoai1 NVARCHAR(100) NOT NULL,
        TheLoai2 NVARCHAR(100) NULL,
        TheLoai3 NVARCHAR(100) NULL,
        Poster NVARCHAR(500) NOT NULL,
        Trailer NVARCHAR(500) NOT NULL,
        MoTa NVARCHAR(MAX) NOT NULL
    );

    INSERT INTO @PhimMau
        (STT, TenCu, SoPhutCu, TenPhim, ThoiLuong, NgayKhoiChieu, QuocGia, DoTuoi,
         TheLoai1, TheLoai2, TheLoai3, Poster, Trailer, MoTa)
    VALUES
        (1, N'DEMO - Mật mã thành phố', 120,
         N'Mưa Đỏ', 124, '20250822', N'Việt Nam', 'T13',
         N'Chiến tranh', N'Hành động', NULL, N'M01.jpeg',
         N'https://www.youtube.com/watch?v=BD6PoZJdt_M',
         N'Mùa hè năm 1972, Cường cùng những người lính trẻ băng qua sông Thạch Hãn để bảo vệ Thành cổ Quảng Trị. Trong 81 ngày đêm chiến đấu, họ chia sẻ với nhau cả nỗi sợ lẫn những ước mơ còn dang dở.'),

        (2, N'DEMO - Chuyến xe mùa hè', 105,
         N'Doraemon: Nobita thám hiểm vùng đất mới', 92, '19820313', N'Nhật Bản', 'P',
         N'Hoạt hình', N'Phiêu lưu', N'Gia đình', N'M02.jpeg',
         N'https://www.youtube.com/watch?v=hLPH2X0gTcA&t=177s',
         N'Chú chó Peko tìm thấy bức ảnh chụp một pho tượng bí ẩn giữa rừng rậm châu Phi. Doraemon, Nobita và nhóm bạn lên đường tìm pho tượng rồi khám phá bí mật về quê hương của Peko.'),

        (3, N'DEMO - Hành tinh xanh', 130,
         N'Địa Đạo: Mặt Trời Trong Bóng Tối', 125, '20250404', N'Việt Nam', 'T16',
         N'Lịch sử', N'Chiến tranh', N'Hành động', N'M03.jpeg',
         N'https://www.youtube.com/watch?v=xh6IDHjvytU',
         N'Năm 1967, đội du kích của Bảy Theo nhận nhiệm vụ bảo vệ một nhóm tình báo trong địa đạo Củ Chi. Mỗi lần liên lạc với bên ngoài đều có thể khiến cả căn cứ bị phát hiện.'),

        (4, N'DEMO - Vương quốc mây', 95,
         N'Bố Già', 128, '20210312', N'Việt Nam', 'T13',
         N'Hài', N'Gia đình', NULL, N'M04.jpeg',
         N'https://www.youtube.com/watch?v=RT5agCvvDz8',
         N'Trong một con hẻm ở Sài Gòn, Ba Sang luôn lo chuyện của cả đại gia đình. Quắn muốn cha sống cho mình nhiều hơn, nhưng cách hai cha con bày tỏ tình thương lại thường dẫn đến những cuộc cãi vã.'),

        (5, N'DEMO - Căn phòng bí ẩn', 110,
         N'Đào, Phở và Piano', 100, '20240210', N'Việt Nam', 'T13',
         N'Lịch sử', N'Chiến tranh', N'Tình cảm', N'M05.jpeg',
         N'https://www.youtube.com/watch?v=qn1t_biQigc',
         N'Hà Nội, tháng 2 năm 1947. Giữa những giờ cuối ở chiến lũy, một đôi trẻ tìm cách gặp lại nhau. Quanh họ, người họa sĩ, vợ chồng bán phở và những người ở lại đều có điều muốn làm trước lúc rời phố.'),

        (6, N'DEMO - Gặp nhau ngày mưa', 115,
         N'Bò Sữa Bay', 108, '20261106', N'Việt Nam', 'T18',
         N'Hài', N'Tình cảm', N'Hành động', N'M06.jpeg',
         N'https://www.youtube.com/watch?v=RanFyuYyxdQ',
         N'Tại một trang trại ở Mộc Châu, nhóm nghiên cứu theo đuổi công thức sữa có thể giúp con người hồi phục và trẻ lại. Bí mật của trang trại kéo những người trẻ vào hàng loạt tình huống trớ trêu.'),

        (7, N'DEMO - Cuộc đua ánh sáng', 140,
         N'Mắt Biếc', 117, '20191220', N'Việt Nam', 'T16',
         N'Tình cảm', N'Tâm lý', NULL, N'M07.jpeg',
         N'https://www.youtube.com/watch?v=ITlQ0oU7tDA',
         N'Ngạn và Hà Lan lớn lên bên nhau ở làng Đo Đo. Khi cả hai ra thành phố đi học, Hà Lan bị cuốn vào một cuộc sống mới còn Ngạn vẫn giữ tình cảm từ thời thơ ấu.'),

        (8, N'DEMO - Người bạn tí hon', 90,
         N'Hôn Lễ Của Em', 115, '20210430', N'Trung Quốc', 'T13',
         N'Tình cảm', N'Tâm lý', NULL, N'M08.jpeg',
         N'https://www.youtube.com/watch?v=E1hcn8pI3a8',
         N'Châu Tiêu Tề, một nam sinh giỏi bơi lội, phải lòng cô bạn mới chuyển trường Vưu Vịnh Từ. Suốt mười lăm năm, những lần gặp lại đặt cả hai trước các lựa chọn khác nhau về tình yêu và tương lai.'),

        (9, N'DEMO - Bóng tối cuối phố', 100,
         N'Lật Mặt 8: Vòng Tay Nắng', 135, '20250430', N'Việt Nam', 'T13',
         N'Gia đình', N'Tâm lý', N'Tình cảm', N'U01.jpg',
         N'https://www.youtube.com/watch?v=9Rj2V8qvKoc',
         N'Một chàng trai muốn theo đuổi âm nhạc trong khi cha mong con có một tương lai ổn định. Ước mơ lên sân khấu của cậu khiến ba thế hệ trong gia đình phải học cách lắng nghe nhau.'),

        (10, N'DEMO - Ngày mai rực rỡ', 125,
         N'Avatar: Lửa và Tro Tàn', 197, '20251219', N'Mỹ', 'T13',
         N'Khoa học viễn tưởng', N'Hành động', N'Phiêu lưu', N'U02.jpeg',
         N'https://www.youtube.com/watch?v=wIiASgAkk7g',
         N'Sau khi mất con trai, Jake và Neytiri đối mặt với nỗi đau theo những cách khác nhau. Trên Pandora, cuộc chạm trán với tộc Tro do Varang dẫn dắt đẩy gia đình Sully vào một cuộc chiến mới.');

    -- 2. Dùng lại đúng bản ghi cũ. Nếu gặp hai phim cùng tên, tên cũ lẫn
    -- tên mới, hoặc poster khác, dừng trước khi ghi để tránh sửa nhầm phim.
    DECLARE @DaCo TABLE (STT INT, MaPhim INT PRIMARY KEY, DungPoster BIT);
    INSERT INTO @DaCo (STT, MaPhim, DungPoster)
    SELECT m.STT, p.MaPhim,
           CASE WHEN RIGHT(N'/' + REPLACE(RTRIM(p.Poster), N'\', N'/'),
                           LEN(m.Poster) + 1) = N'/' + m.Poster
                     OR (p.TenPhim = m.TenCu AND NULLIF(LTRIM(RTRIM(p.Poster)), N'') IS NULL)
                THEN 1 ELSE 0 END
    FROM @PhimMau m
    JOIN dbo.Phim p WITH (UPDLOCK, HOLDLOCK) ON p.TenPhim IN (m.TenCu, m.TenPhim);

    IF EXISTS (SELECT STT FROM @DaCo GROUP BY STT HAVING COUNT(*) > 1 OR MIN(CONVERT(INT, DungPoster)) = 0)
    BEGIN
        SELECT p.MaPhim, p.TenPhim, p.Poster, m.Poster AS PosterMau
        FROM @DaCo d JOIN dbo.Phim p ON p.MaPhim = d.MaPhim
        JOIN @PhimMau m ON m.STT = d.STT
        WHERE d.DungPoster = 0 OR d.STT IN (SELECT STT FROM @DaCo GROUP BY STT HAVING COUNT(*) > 1);
        THROW 50031, N'Trùng phim hoặc poster khác mẫu. Xem các dòng trên và kiểm tra trước khi chạy lại.', 1;
    END;

    -- Chỉ đổi thời lượng khi có thể cập nhật đồng thời tất cả suất tương lai của phim.
    DECLARE @DoiThoiLuong TABLE (MaPhim INT PRIMARY KEY, ThoiLuong INT);
    DECLARE @HienTai DATETIME = DATEADD(HOUR, 7, GETUTCDATE());
    INSERT @DoiThoiLuong (MaPhim, ThoiLuong)
    SELECT p.MaPhim, m.ThoiLuong
    FROM dbo.Phim p JOIN @DaCo d ON d.MaPhim = p.MaPhim
    JOIN @PhimMau m ON m.STT = d.STT
    WHERE p.ThoiLuong <> m.ThoiLuong AND NOT EXISTS (
        SELECT 1 FROM dbo.LichChieu lc WITH (UPDLOCK, HOLDLOCK)
        WHERE lc.MaPhim = p.MaPhim AND lc.TrangThai <> N'Đã hủy'
          AND lc.ThoiGianKetThuc > @HienTai
          AND (lc.ThoiGianBatDau <= @HienTai OR EXISTS (
              SELECT 1 FROM dbo.Ve v WITH (UPDLOCK, HOLDLOCK) WHERE v.MaLichChieu = lc.MaLichChieu))
    );

    UPDATE p
    SET TenPhim = m.TenPhim, ThoiLuong = COALESCE(t.ThoiLuong, p.ThoiLuong), NgayKhoiChieu = m.NgayKhoiChieu,
        QuocGia = m.QuocGia, DoTuoi = m.DoTuoi, Poster = m.Poster,
        Trailer = m.Trailer, MoTa = m.MoTa
    FROM dbo.Phim p
    JOIN @DaCo d ON d.MaPhim = p.MaPhim
    JOIN @PhimMau m ON m.STT = d.STT
    LEFT JOIN @DoiThoiLuong t ON t.MaPhim = p.MaPhim;

    -- Bao gồm cả suất ngoài hai ngày demo. Trigger sẽ hủy giao dịch nếu lịch mới bị trùng.
    UPDATE lc SET ThoiGianKetThuc = DATEADD(MINUTE, t.ThoiLuong, lc.ThoiGianBatDau)
    FROM dbo.LichChieu lc JOIN @DoiThoiLuong t ON t.MaPhim = lc.MaPhim
    WHERE lc.TrangThai <> N'Đã hủy' AND lc.ThoiGianBatDau > @HienTai;

    INSERT INTO dbo.Phim
        (TenPhim, ThoiLuong, NgayKhoiChieu, QuocGia, DoTuoi, Poster, Trailer, MoTa, TrangThai)
    SELECT m.TenPhim, m.ThoiLuong, m.NgayKhoiChieu, m.QuocGia, m.DoTuoi,
           m.Poster, m.Trailer, m.MoTa, N'Đang chiếu'
    FROM @PhimMau m
    WHERE NOT EXISTS (SELECT 1 FROM @DaCo d WHERE d.STT = m.STT);

    -- 3. Đồng bộ thể loại của 10 phim mẫu. Giữ nguyên danh mục dùng chung.
    DECLARE @NhomPhim TABLE (
        MaPhim INT, TenTheLoai NVARCHAR(100), PRIMARY KEY (MaPhim, TenTheLoai)
    );
    INSERT INTO @NhomPhim (MaPhim, TenTheLoai)
    SELECT DISTINCT p.MaPhim, x.TenTheLoai
    FROM @PhimMau m JOIN dbo.Phim p ON p.TenPhim = m.TenPhim
    CROSS APPLY (VALUES (m.TheLoai1), (m.TheLoai2), (m.TheLoai3)) x(TenTheLoai)
    WHERE x.TenTheLoai IS NOT NULL;

    DECLARE @TheLoaiMau TABLE (TenTheLoai NVARCHAR(100) PRIMARY KEY);
    INSERT INTO @TheLoaiMau SELECT DISTINCT TenTheLoai FROM @NhomPhim;
    IF NOT EXISTS (SELECT 1 FROM @TheLoaiMau WHERE TenTheLoai = N'Kinh dị')
        INSERT INTO @TheLoaiMau VALUES (N'Kinh dị');

    INSERT INTO dbo.TheLoai (TenTheLoai)
    SELECT m.TenTheLoai FROM @TheLoaiMau m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TheLoai t WHERE t.TenTheLoai = m.TenTheLoai);

    DELETE pt
    FROM dbo.Phim_TheLoai pt JOIN dbo.TheLoai t ON t.MaTheLoai = pt.MaTheLoai
    WHERE EXISTS (SELECT 1 FROM @NhomPhim n WHERE n.MaPhim = pt.MaPhim)
      AND NOT EXISTS (SELECT 1 FROM @NhomPhim n
                      WHERE n.MaPhim = pt.MaPhim AND n.TenTheLoai = t.TenTheLoai);

    INSERT INTO dbo.Phim_TheLoai (MaPhim, MaTheLoai)
    SELECT n.MaPhim, t.MaTheLoai
    FROM @NhomPhim n JOIN dbo.TheLoai t ON t.TenTheLoai = n.TenTheLoai
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Phim_TheLoai pt
                      WHERE pt.MaPhim = n.MaPhim AND pt.MaTheLoai = t.MaTheLoai);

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

    DECLARE @LichMau TABLE (
        MaPhong INT, MaPhim INT, BatDau DATETIME, ThoiLuong INT,
        SoPhutCu INT, GiaVe DECIMAL(18,2), PRIMARY KEY (MaPhong, BatDau)
    );
    INSERT INTO @LichMau (MaPhong, MaPhim, BatDau, ThoiLuong, SoPhutCu, GiaVe)
        SELECT p.MaPhong, f.MaPhim,
               DATEADD(MINUTE, k.PhutBatDau,
                   CAST(DATEADD(DAY, n.SoNgay, @NgayBatDau) AS DATETIME)) AS BatDau,
               f.ThoiLuong, pm.SoPhutCu,
               CAST(70000 + (k.STT - 1) * 10000 AS DECIMAL(18,2)) AS GiaVe
        FROM @PhongMau m
        JOIN dbo.PhongChieu p ON p.TenPhong = m.TenPhong
        CROSS JOIN (VALUES (0), (1)) n(SoNgay)
        CROSS JOIN (VALUES (1,540), (2,780), (3,1020)) k(STT, PhutBatDau)
        JOIN @PhimMau pm ON pm.STT = ((m.STT - 1) * 3 + k.STT - 1) % 10 + 1
        JOIN dbo.Phim f ON f.TenPhim = pm.TenPhim
        WHERE p.TrangThai = N'Hoạt động' AND f.TrangThai = N'Đang chiếu';

    -- Chỉ sửa giờ kết thúc của suất khớp mẫu cũ trong hai ngày trên,
    -- chưa bán vé, còn đủ 15 phút dọn phòng và giữ nguyên giờ bắt đầu.
    UPDATE lc
    SET ThoiGianKetThuc = DATEADD(MINUTE, m.ThoiLuong, m.BatDau)
    FROM dbo.LichChieu lc
    JOIN @LichMau m ON m.MaPhong = lc.MaPhong AND m.MaPhim = lc.MaPhim
        AND m.BatDau = lc.ThoiGianBatDau AND m.GiaVe = lc.GiaVeCoBan
    WHERE lc.TrangThai = N'Sắp chiếu' AND m.ThoiLuong <> m.SoPhutCu
      AND lc.ThoiGianKetThuc = DATEADD(MINUTE, m.SoPhutCu, m.BatDau)
      AND NOT EXISTS (SELECT 1 FROM dbo.Ve v WITH (UPDLOCK, HOLDLOCK)
                      WHERE v.MaLichChieu = lc.MaLichChieu)
      AND NOT EXISTS (
          SELECT 1 FROM dbo.LichChieu k
          WHERE k.MaPhong = lc.MaPhong AND k.MaLichChieu <> lc.MaLichChieu
            AND k.TrangThai <> N'Đã hủy'
            AND m.BatDau < DATEADD(MINUTE, 15, k.ThoiGianKetThuc)
            AND k.ThoiGianBatDau < DATEADD(MINUTE, m.ThoiLuong + 15, m.BatDau)
      );

    INSERT INTO dbo.LichChieu
        (MaPhim, MaPhong, ThoiGianBatDau, ThoiGianKetThuc, GiaVeCoBan, TrangThai)
    SELECT m.MaPhim, m.MaPhong, m.BatDau,
           DATEADD(MINUTE, m.ThoiLuong, m.BatDau), m.GiaVe, N'Sắp chiếu'
    FROM @LichMau m
    -- Chỉ suất chưa hủy mới giữ phòng và khoảng dọn phòng 15 phút.
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.LichChieu lc
        WHERE lc.MaPhong = m.MaPhong
          AND lc.TrangThai <> N'Đã hủy'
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

    -- Kiểm tra thông tin đang lưu. Nếu có suất giữ thời lượng cũ,
    -- xem lại vé đã bán và lịch của phòng trước khi đổi giờ thủ công.
    SELECT p.MaPhim, p.TenPhim, p.ThoiLuong, p.NgayKhoiChieu, p.QuocGia, p.DoTuoi,
           g.TheLoai, p.Poster, p.Trailer, p.MoTa, p.TrangThai
    FROM @PhimMau m JOIN dbo.Phim p ON p.TenPhim = m.TenPhim
    OUTER APPLY (
        SELECT STRING_AGG(CONVERT(NVARCHAR(MAX), t.TenTheLoai), N', ') AS TheLoai
        FROM dbo.Phim_TheLoai pt JOIN dbo.TheLoai t ON t.MaTheLoai = pt.MaTheLoai
        WHERE pt.MaPhim = p.MaPhim
    ) g
    ORDER BY m.STT;

    SELECT lc.MaLichChieu, p.TenPhim, lc.ThoiGianBatDau, lc.ThoiGianKetThuc,
           p.ThoiLuong AS SoPhutPhim, N'Giữ nguyên giờ đã lập' AS GhiChu
    FROM dbo.LichChieu lc JOIN dbo.Phim p ON p.MaPhim = lc.MaPhim
    JOIN @PhimMau m ON m.TenPhim = p.TenPhim
    WHERE lc.ThoiGianBatDau > DATEADD(HOUR, 7, GETUTCDATE())
      AND lc.TrangThai <> N'Đã hủy'
      AND lc.ThoiGianKetThuc <> DATEADD(MINUTE, p.ThoiLuong, lc.ThoiGianBatDau)
    ORDER BY lc.ThoiGianBatDau;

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
          AND lc.TrangThai <> N'Đã hủy'
    UNION ALL
    SELECT N'Dịch vụ', COUNT(*) FROM dbo.DichVu d JOIN @DichVuMau m ON m.TenDichVu = d.TenDichVu
    UNION ALL
    SELECT N'Khách hàng Demo', COUNT(*) FROM dbo.KhachHang kh JOIN @KhachMau m ON m.TenDangNhap = kh.TenDangNhap;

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
