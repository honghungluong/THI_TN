-- =============================================================================
-- PHÂN QUYỀN SERVER0
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Chạy sau   : 5_CreateViews_Server-0.sql, 6_CreateSP_SinhVienThi_Server-0.sql
--              (cần có sẵn view v_GetCoSo, v_GetSinhVien và SP sp_SinhVienThi,
--              sp_TimServerSinhVien)
-- Nội dung   : tạo Login SINHVIEN, User sv, Role SINHVIEN; cấp quyền EXECUTE
--              sp_SinhVienThi, sp_TimServerSinhVien và SELECT v_GetCoSo,
--              v_GetSinhVien cho Role SINHVIEN
-- =============================================================================
USE [master];
GO

-- 1. TẠO LOGIN 'SINHVIEN' Ở CẤP SERVER (nếu chưa có)
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE [name] = N'SINHVIEN')
BEGIN
    CREATE LOGIN [SINHVIEN]
    WITH PASSWORD = N'sinhvien', -- Mật khẩu theo quy ước của bạn
        DEFAULT_DATABASE = [TN_CSDLPT],
        CHECK_EXPIRATION = OFF,
        CHECK_POLICY = OFF;
    PRINT N'Đã tạo Login SINHVIEN thành công.';
END
GO

USE [TN_CSDLPT];
GO

-- 2. TẠO ROLE VÀ USER 'SINHVIEN' TRONG DATABASE 'TN_CSDLPT'
-- Tạo Role SINHVIEN nếu chưa tồn tại
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = N'SINHVIEN' AND [type] = 'R')
BEGIN
    CREATE ROLE [SINHVIEN];
    PRINT N'Đã tạo Role SINHVIEN.';
END

-- Tạo Database User cho Login SINHVIEN nếu chưa có
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = N'sv' AND [type] = 'S')
BEGIN
    CREATE USER [sv] FOR LOGIN [SINHVIEN];
    PRINT N'Đã tạo User sv.';
END

-- Gán User SINHVIEN vào Role SINHVIEN
ALTER ROLE [SINHVIEN] ADD MEMBER [sv];
GO

-- 4. CẤP QUYỀN THỰC THI THỦ TỤC CHO ROLE 'SINHVIEN'
GRANT EXECUTE ON dbo.sp_SinhVienThi TO [SINHVIEN];
PRINT N'Đã cấp quyền EXECUTE sp_SinhVienThi cho Role SINHVIEN.';
GO

-- 4.1. Cấp quyền thực thi sp_TimServerSinhVien (tìm server của sinh viên khi đăng nhập)
GRANT EXECUTE ON dbo.sp_TimServerSinhVien TO [SINHVIEN];
PRINT N'Đã cấp quyền EXECUTE sp_TimServerSinhVien cho Role SINHVIEN.';
GO

-- 5. Cấp quyền SELECT trên View dbo.v_GetCoSo cho Role SINHVIEN
GRANT SELECT ON dbo.v_GetCoSo TO [SINHVIEN];
PRINT N'Đã cấp quyền SELECT v_GetCoSo cho Role SINHVIEN.';
GO

-- 6. Cấp quyền SELECT trên View dbo.v_GetSinhVien cho Role SINHVIEN
GRANT SELECT ON dbo.v_GetSinhVien TO [SINHVIEN];
PRINT N'Đã cấp quyền SELECT v_GetSinhVien cho Role SINHVIEN.';
GO

