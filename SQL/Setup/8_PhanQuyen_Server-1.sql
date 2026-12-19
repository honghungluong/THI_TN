-- =============================================================================
-- PHÂN QUYỀN SERVER1 (cơ sở 1, Pub_CoSo1)
-- Chạy trên  : SERVER1
-- Chạy sau   : 4_StartSnapshot_Server-0.sql (SERVER1 đã đồng bộ xong, có bảng
--              BODE, GIAOVIEN_DANGKY, BANGDIEM), 7_CreateSP_LayDeThi_Server-1-2.sql
-- Nội dung   : tạo Login SINHVIEN, User sv; tạo Role TRUONG, COSO, GIANGVIEN,
--              SINHVIEN và cấp quyền trên BODE, GIAOVIEN_DANGKY, BANGDIEM
-- Chạy trước : 9_CreateSP_DangNhap_Server-1-2.sql, 10_CreateLogin_GiangVien_Server-1-2.sql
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
-- 1.5. TRUONG được quản lý KHOA (thêm / sửa / xóa khoa trong FormKhoa)
GRANT INSERT, UPDATE, DELETE ON dbo.KHOA TO [TRUONG];
GO
-- 1.6. TRUONG chỉ xem Lớp, Môn học, Sinh viên, Giảng viên (không thêm / sửa / xóa) - thu hồi nếu đã từng cấp
REVOKE INSERT, UPDATE, DELETE ON dbo.LOP FROM [TRUONG];
REVOKE INSERT, UPDATE, DELETE ON dbo.MONHOC FROM [TRUONG];
REVOKE INSERT, UPDATE, DELETE ON dbo.SINHVIEN FROM [TRUONG];
REVOKE INSERT, UPDATE, DELETE ON dbo.GIAOVIEN FROM [TRUONG];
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
-- 2.2. COSO quản lý Giảng viên của cơ sở mình (thêm / sửa / xóa trong FormGiangVien).
--      db_owner đã bao gồm quyền này, GRANT thêm cho rõ ràng trong báo cáo.
--      GIAOVIEN được nhân bản đủ về mọi site, ghi ở đây sẽ merge về SERVER0 và cơ sở kia;
--      app chỉ cho COSO thao tác với giảng viên thuộc khoa của cơ sở mình.
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.GIAOVIEN TO [COSO];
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
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.BODE TO [GIANGVIEN];
GO
-- 3.3. Cấp quyền SELECT, INSERT, UPDATE, DELETE trên bảng GIAOVIEN_DANGKY cho role GIANGVIEN
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.GIAOVIEN_DANGKY TO [GIANGVIEN];
GO

-- 4. Tạo Database Role với tên là 'SINHVIEN'

-- 4.1. Cấp quyền chỉ đọc cho role SINHVIEN
ALTER ROLE [db_datareader] ADD MEMBER [SINHVIEN];
GO
-- 4.2. Cấp quyền Thi cho role SINHVIEN
GRANT SELECT, INSERT, UPDATE ON dbo.BANGDIEM TO [SINHVIEN];
GO

-- 4.3. Cấp quyền thực thi sp_LayDeThi (lấy đề thi) cho Role SINHVIEN
GRANT EXECUTE ON dbo.sp_LayDeThi TO [SINHVIEN];
GO