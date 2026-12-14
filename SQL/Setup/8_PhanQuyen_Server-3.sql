-- =============================================================================
-- PHÂN QUYỀN SERVER3 (site tra cứu, Pub_TraCuu)
-- Chạy trên  : SERVER3
-- Chạy sau   : 4_StartSnapshot_Server-0.sql (SERVER3 đã nhận snapshot/đồng bộ
--              xong thì mới có các bảng)
-- Nội dung   : tạo Role TRUONG, COSO, GIANGVIEN (không tạo Login SINHVIEN)
-- =============================================================================
USE [TN_CSDLPT];
GO

-- 1. Tạo Database Role với tên là 'TRUONG'
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = N'TRUONG' AND [type] = 'R')
BEGIN
    CREATE ROLE [TRUONG];
    PRINT N'Đã tạo Role TRUONG.';
END
ELSE
    PRINT N'Role TRUONG đã tồn tại, bỏ qua.';
GO
-- 1.2. Thêm quyền db_datareader (đọc dữ liệu trên toàn bộ Database) cho role TRUONG
ALTER ROLE [db_datareader] ADD MEMBER [TRUONG];
GO
-- 1.3. Thêm quyền db_securityadmin (quản lý quyền, role, user trong Database) cho role TRUONG
ALTER ROLE [db_securityadmin] ADD MEMBER [TRUONG];
GO
-- 1.4. Thêm quyền db_accessadmin cho role TRUONG
ALTER ROLE [db_accessadmin] ADD MEMBER [TRUONG];
GO

-- 2. Tạo Database Role với tên là 'COSO'
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = N'COSO' AND [type] = 'R')
BEGIN
    CREATE ROLE [COSO];
    PRINT N'Đã tạo Role COSO.';
END
ELSE
    PRINT N'Role COSO đã tồn tại, bỏ qua.';
GO
-- 2.1. Cấp quyền Owner cho role COSO
ALTER ROLE [db_owner] ADD MEMBER [COSO];
GO

-- 3. Tạo Database Role với tên là 'GIANGVIEN'
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = N'GIANGVIEN' AND [type] = 'R')
BEGIN
    CREATE ROLE [GIANGVIEN];
    PRINT N'Đã tạo Role GIANGVIEN.';
END
ELSE
    PRINT N'Role GIANGVIEN đã tồn tại, bỏ qua.';
GO
-- 3.1. Cấp quyền chỉ đọc cho role GIANGVIEN
ALTER ROLE [db_datareader] ADD MEMBER [GIANGVIEN];
GO
-- 3.2. Cấp quyền SELECT, INSERT, UPDATE, DELETE trên bảng BODE cho role GIANGVIEN
-- GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.BODE TO [GIANGVIEN];
-- GO

