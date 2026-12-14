-- =============================================================================
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Nội dung   : tạo SP sp_SinhVienThi, sp_TimServerSinhVien
-- =============================================================================
USE [TN_CSDLPT];
GO

-- TẠO STORED PROCEDURE sp_SinhVienThi VỚI THAM SỐ @ngay_thi
IF OBJECT_ID('dbo.sp_SinhVienThi', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_SinhVienThi;
GO
CREATE PROC dbo.sp_SinhVienThi
    @masv NCHAR(8),  -- Tham số mã sinh viên
	@ngay_thi DATE   -- Tham số ngày thi truyền vào
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT
        SV.MASV,
        SV.HO,
        SV.TEN,
		L.MALOP,
		L.TENLOP,
		CS.TENCS
    FROM dbo.SINHVIEN SV
    INNER JOIN dbo.LOP L ON SV.MALOP = L.MALOP
    INNER JOIN dbo.GIAOVIEN_DANGKY DK ON L.MALOP = DK.MALOP
	INNER JOIN dbo.KHOA K ON L.MAKH = K.MAKH
	INNER JOIN dbo.COSO CS ON K.MACS = CS.MACS
    WHERE SV.MASV = @masv
	AND CAST(DK.NGAYTHI AS DATE) = @ngay_thi;
END
GO

-- =============================================================================
-- TẠO STORED PROCEDURE sp_TimServerSinhVien
-- Mục đích : sinh viên đăng nhập không cần chọn cơ sở. App gọi SP này trên
--            SERVER0 (bằng login SINHVIEN) để biết sinh viên thuộc cơ sở nào,
--            phân mảnh của cơ sở đó nằm ở server nào, rồi kết nối sang server đó.
-- Cách map : MACS của sinh viên (SINHVIEN -> LOP -> KHOA -> COSO) được so với
--            bộ lọc của article COSO trong từng publication Pub_CoSo%
--            (vd Pub_CoSo1 lọc [MACS] = 'CS1'), rồi lấy subscriber của publication
--            đó (sysmergesubscriptions). Không dựa vào phần mô tả "Cơ sở 1/2".
-- Kết quả  : 0 dòng nếu không có mã sinh viên; 1 dòng gồm MASV, HO, TEN, MALOP,
--            MACS, TENCS, TENSERVER nếu có.
-- =============================================================================
IF OBJECT_ID('dbo.sp_TimServerSinhVien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TimServerSinhVien;
GO
CREATE PROC dbo.sp_TimServerSinhVien
    @masv CHAR(8)   -- Mã sinh viên
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        SV.MASV,
        SV.HO,
        SV.TEN,
        L.MALOP,
        CS.MACS,
        CS.TENCS,
        SUBS.subscriber_server AS TENSERVER
    FROM dbo.SINHVIEN SV
    INNER JOIN dbo.LOP L   ON SV.MALOP = L.MALOP
    INNER JOIN dbo.KHOA K  ON L.MAKH = K.MAKH
    INNER JOIN dbo.COSO CS ON K.MACS = CS.MACS
    -- Article COSO của publication có bộ lọc đúng MACS của sinh viên
    INNER JOIN dbo.sysmergearticles ART
        ON ART.name = N'COSO'
       AND REPLACE(REPLACE(ART.subset_filterclause, ' ', ''), '''', '')
           = N'[MACS]=' + RTRIM(CS.MACS)
    INNER JOIN dbo.sysmergepublications PUBS
        ON PUBS.pubid = ART.pubid
       AND PUBS.name LIKE 'Pub_CoSo%'
    -- Subscriber của publication đó (bỏ dòng của chính Publisher)
    INNER JOIN dbo.sysmergesubscriptions SUBS
        ON SUBS.pubid = PUBS.pubid
       AND SUBS.subscriber_server <> PUBS.publisher
    WHERE SV.MASV = @masv;
END
GO
