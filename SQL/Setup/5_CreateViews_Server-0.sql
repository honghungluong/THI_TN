-- =============================================================================
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Nội dung   : tạo view v_GetCoSo, v_GetSinhVien
-- =============================================================================
USE [TN_CSDLPT];
GO

-- v_GetCoSo
IF OBJECT_ID(N'dbo.v_GetCoSo', N'V') IS NOT NULL
    DROP VIEW dbo.v_GetCoSo;
GO

CREATE VIEW dbo.v_GetCoSo
AS
SELECT
    PUBS.[description] AS TENCS,
    SUBS.[subscriber_server] AS TENSERVER
FROM dbo.sysmergepublications AS PUBS
INNER JOIN dbo.sysmergesubscriptions AS SUBS
	ON PUBS.pubid = SUBS.pubid
	AND PUBS.publisher != SUBS.subscriber_server
WHERE PUBS.name LIKE 'Pub_CoSo%'; -- Chỉ lấy các publication bắt đầu bằng Pub_CoSo
GO

-- v_GetSinhVien
IF OBJECT_ID(N'dbo.v_GetSinhVien', N'V') IS NOT NULL
    DROP VIEW dbo.v_GetSinhVien;
GO

CREATE VIEW dbo.v_GetSinhVien
AS
SELECT
    SV.MASV,
	SV.HO,
	SV.TEN,
    L.MALOP,
	L.TENLOP,
	K.MAKH,
	K.TENKH,
	CS.MACS, 
	CS.TENCS
FROM dbo.SINHVIEN SV
INNER JOIN dbo.LOP L ON SV.MALOP = L.MALOP
INNER JOIN dbo.KHOA K ON L.MAKH = K.MAKH
INNER JOIN dbo.COSO CS ON K.MACS = CS.MACS
GO
