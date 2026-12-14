-- =============================================================================
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Nội dung   : tạo SP sp_SinhVienThi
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