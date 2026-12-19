-- =============================================================================
-- SP KIỂM TRA MÃ ĐÃ TỒN TẠI TRÊN TOÀN HỆ THỐNG (mọi cơ sở)
-- Chạy trên  : SERVER0 (Publisher - có dữ liệu LOP, SINHVIEN của cả 2 cơ sở)
-- Chạy sau   : 1_Initialize_Structure_and_Data_Server-0.sql
--
-- Lý do: SERVER1 / SERVER2 chỉ có phân mảnh của cơ sở mình và không có linked
-- server, nên form Nhập sinh viên (FormSinhVien) gọi SP này trên SERVER0
-- (Program.connstr_publisher) để không tạo trùng mã khoa / tên khoa / mã lớp /
-- tên lớp / mã SV / mã môn / tên môn
-- với cơ sở khác (trùng sẽ làm lỗi đồng bộ merge về SERVER0).
--
-- Tham số:
--   @loai        : 'MAKH' | 'TENKH' | 'MALOP' | 'TENLOP' | 'MASV' | 'MAMH' | 'TENMH'
--                  | 'MAMH_DUNG' (số dòng BODE + GIAOVIEN_DANGKY + BANGDIEM của mọi
--                  cơ sở đang dùng môn @ma -> > 0 thì không được xóa môn)
--                  | 'MASV_DUNG' (số dòng BANGDIEM của sinh viên @ma -> > 0 thì không xóa SV)
--                  | 'MAGV' (mã giảng viên, kể cả TR / nhân viên cơ sở)
--                  | 'MAGV_DUNG' (số dòng BODE + GIAOVIEN_DANGKY của giảng viên @ma ở mọi
--                  cơ sở -> > 0 thì không xóa giảng viên)
--   @ma          : giá trị cần kiểm tra
--   @boquamalop  : (chỉ dùng với 'TENLOP') bỏ qua lớp có mã này - dùng khi
--                  sửa tên của chính lớp đó
--   @boquamakh   : (chỉ dùng với 'TENKH') bỏ qua khoa có mã này
--   @boquamamh   : (chỉ dùng với 'TENMH') bỏ qua môn có mã này
-- Dùng cho: FormKhoa, FormLop, FormSinhVien, FormMonHoc, FormGiangVien
-- Kết quả: 1 cột, 1 dòng = số bản ghi trùng (0 = chưa tồn tại)
-- =============================================================================
USE [TN_CSDLPT];
GO

IF OBJECT_ID(N'dbo.sp_KiemTraMaTonTai', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_KiemTraMaTonTai;
GO

CREATE PROCEDURE dbo.sp_KiemTraMaTonTai
    @loai       VARCHAR(10),
    @ma         NVARCHAR(200),
    @boquamalop CHAR(8) = NULL,
    @boquamakh  NCHAR(8) = NULL,
    @boquamamh  CHAR(5) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @ma = LTRIM(RTRIM(@ma));

    IF @loai = 'MAKH'
        SELECT COUNT(*) FROM dbo.KHOA WHERE MAKH = @ma;
    ELSE IF @loai = 'TENKH'
        SELECT COUNT(*) FROM dbo.KHOA
        WHERE TENKH = @ma AND (@boquamakh IS NULL OR MAKH <> @boquamakh);
    ELSE IF @loai = 'MALOP'
        SELECT COUNT(*) FROM dbo.LOP WHERE MALOP = @ma;
    ELSE IF @loai = 'TENLOP'
        SELECT COUNT(*) FROM dbo.LOP
        WHERE TENLOP = @ma AND (@boquamalop IS NULL OR MALOP <> @boquamalop);
    ELSE IF @loai = 'MASV'
        SELECT COUNT(*) FROM dbo.SINHVIEN WHERE MASV = @ma;
    ELSE IF @loai = 'MAMH'
        SELECT COUNT(*) FROM dbo.MONHOC WHERE MAMH = @ma;
    ELSE IF @loai = 'TENMH'
        SELECT COUNT(*) FROM dbo.MONHOC
        WHERE TENMH = @ma AND (@boquamamh IS NULL OR MAMH <> @boquamamh);
    ELSE IF @loai = 'MAMH_DUNG'
        SELECT (SELECT COUNT(*) FROM dbo.BODE WHERE MAMH = @ma)
             + (SELECT COUNT(*) FROM dbo.GIAOVIEN_DANGKY WHERE MAMH = @ma)
             + (SELECT COUNT(*) FROM dbo.BANGDIEM WHERE MAMH = @ma);
    ELSE IF @loai = 'MASV_DUNG'
        SELECT COUNT(*) FROM dbo.BANGDIEM WHERE MASV = @ma;
    ELSE IF @loai = 'MAGV'
        SELECT COUNT(*) FROM dbo.GIAOVIEN WHERE MAGV = @ma;
    ELSE IF @loai = 'MAGV_DUNG'
        SELECT (SELECT COUNT(*) FROM dbo.BODE WHERE MAGV = @ma)
             + (SELECT COUNT(*) FROM dbo.GIAOVIEN_DANGKY WHERE MAGV = @ma);
    ELSE
        RAISERROR(N'@loai không hợp lệ (MAKH | TENKH | MALOP | TENLOP | MASV | MAMH | TENMH | MAMH_DUNG | MASV_DUNG | MAGV | MAGV_DUNG).', 16, 1);
END
GO

PRINT N'Đã tạo SP dbo.sp_KiemTraMaTonTai trên SERVER0.';
GO
