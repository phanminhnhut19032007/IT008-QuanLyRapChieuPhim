-- Nâng cấp CinemaDB hiện có. Mỗi ghế đôi vẫn có hai mã và hai giá vé.
-- ViTriDoi: 0 = đơn, 1 = trái, 2 = phải. LoiDiSauCot: NULL = tự động, 0 = không chia.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.PhongChieu', N'LoiDiSauCot') IS NULL
    ALTER TABLE dbo.PhongChieu ADD LoiDiSauCot INT NULL CHECK (LoiDiSauCot BETWEEN 0 AND 19);
IF COL_LENGTH(N'dbo.Ghe', N'ViTriDoi') IS NULL
    ALTER TABLE dbo.Ghe ADD ViTriDoi TINYINT NOT NULL DEFAULT 0 CHECK (ViTriDoi BETWEEN 0 AND 2);
IF COL_LENGTH(N'dbo.Ghe', N'BiKhoa') IS NULL
    ALTER TABLE dbo.Ghe ADD BiKhoa BIT NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.Ghe', N'BoTrong') IS NULL
    ALTER TABLE dbo.Ghe ADD BoTrong BIT NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.Ve', N'LoaiGheLucDat') IS NULL
    ALTER TABLE dbo.Ve ADD LoaiGheLucDat NVARCHAR(20) NULL;

EXEC sys.sp_executesql N'CREATE OR ALTER VIEW dbo.vw_SoDoGhe
AS
    SELECT g.MaGhe, g.MaPhong, g.TenGhe, g.PhuThu, g.ViTriDoi, g.BiKhoa, g.BoTrong, p.LoiDiSauCot,
           CASE WHEN g.ViTriDoi <> 0 THEN N''Đôi'' ELSE g.LoaiGhe END AS LoaiGhe
    FROM dbo.Ghe g JOIN dbo.PhongChieu p ON p.MaPhong = g.MaPhong;';

-- Lưu loại ghế trên vé để các lần đổi sơ đồ không làm sai lịch sử.
EXEC sys.sp_executesql N'UPDATE v SET LoaiGheLucDat = g.LoaiGhe
FROM dbo.Ve v JOIN dbo.vw_SoDoGhe g ON g.MaGhe = v.MaGhe WHERE v.LoaiGheLucDat IS NULL;';
EXEC sys.sp_executesql N'CREATE OR ALTER TRIGGER dbo.trg_KiemTraViTriGhe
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
COMMIT TRANSACTION;
