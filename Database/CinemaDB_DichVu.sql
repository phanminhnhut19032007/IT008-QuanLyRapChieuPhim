-- Run once on an existing CinemaDB. Existing services and invoices remain unchanged.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.DichVu', N'LoaiDichVu') IS NULL
    ALTER TABLE dbo.DichVu ADD LoaiDichVu NVARCHAR(30) NULL;
IF COL_LENGTH(N'dbo.DichVu', N'MoTa') IS NULL
    ALTER TABLE dbo.DichVu ADD MoTa NVARCHAR(500) NULL;
COMMIT TRANSACTION;
