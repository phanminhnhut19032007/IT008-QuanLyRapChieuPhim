USE CinemaDB;
GO

-- Dong bo Poster cho cac phim demo
UPDATE p
SET p.Poster = m.Poster
FROM dbo.Phim p
JOIN (VALUES
    (N'DEMO - Mật mã thành phố', N'M01.jpeg'),
    (N'DEMO - Chuyến xe mùa hè', N'M02.jpeg'),
    (N'DEMO - Hành tinh xanh', N'M03.jpeg'),
    (N'DEMO - Vương quốc mây', N'M04.jpeg'),
    (N'DEMO - Căn phòng bí ẩn', N'M05.jpeg'),
    (N'DEMO - Gặp nhau ngày mưa', N'M06.jpeg'),
    (N'DEMO - Cuộc đua ánh sáng', N'M07.jpeg'),
    (N'DEMO - Người bạn tí hon', N'M08.jpeg'),
    (N'DEMO - Bóng tối cuối phố', N'U01.jpg'),
    (N'DEMO - Ngày mai rực rỡ', N'U02.jpeg')
) AS m(TenPhim, Poster)
ON p.TenPhim = m.TenPhim;
GO

SELECT MaPhim, TenPhim, Poster
FROM dbo.Phim;