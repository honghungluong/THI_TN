-- =============================================================================
-- TẠO LOGIN BAN ĐẦU CHO GIẢNG VIÊN (dữ liệu mẫu)
-- Chạy trên  : SERVER1 và SERVER2 (từng server một), bằng tài khoản sysadmin (sa)
-- Chạy sau   : 8_PhanQuyen_Server-1.sql / 8_PhanQuyen_Server-2.sql (cần có sẵn các Role)
--
-- Cách làm:
--   Quét bảng GIAOVIEN trên server đang chạy, lấy:
--     + Giảng viên thuộc khoa của cơ sở này (GIAOVIEN JOIN KHOA; bảng KHOA
--       ở mỗi server đã được lọc theo cơ sở khi replicate).
--     + Giảng viên được chỉ định role TRUONG (TR001, MAKH = NULL) -> tạo trên
--       CẢ HAI server vì Login không được replicate.
--   Với mỗi giảng viên: tạo Login (tên = MAGV), tạo User (tên = MAGV, đúng
--   quy ước của SP_DANGNHAP), rồi gán Role.
--
-- Role mặc định là GIANGVIEN. Muốn đổi role cho ai thì sửa bảng @PhanQuyen.
-- Mật khẩu mặc định cho tất cả: @MatKhau (đổi lại khi demo nếu cần).
-- Script chạy lại nhiều lần được: Login / User đã có thì bỏ qua.
-- =============================================================================
USE [TN_CSDLPT];
GO

SET NOCOUNT ON;

-- Kiểm tra đã chạy PhanQuyen chưa
IF DATABASE_PRINCIPAL_ID(N'TRUONG') IS NULL
   OR DATABASE_PRINCIPAL_ID(N'COSO') IS NULL
   OR DATABASE_PRINCIPAL_ID(N'GIANGVIEN') IS NULL
BEGIN
    RAISERROR(N'Chưa có đủ Role TRUONG/COSO/GIANGVIEN. Hãy chạy 8_PhanQuyen_Server-X.sql trước.', 16, 1);
    RETURN;
END

DECLARE @MatKhau NVARCHAR(128) = N'123';

-- Chỉ định role cho từng người, ai không có trong bảng này là GIANGVIEN
DECLARE @PhanQuyen TABLE (MAGV CHAR(8) PRIMARY KEY, ROLENAME SYSNAME NOT NULL);
INSERT INTO @PhanQuyen (MAGV, ROLENAME) VALUES
    ('TR001', N'TRUONG'),
    ('TH001', N'COSO'),
    ('VT001', N'COSO');

-- Danh sách giảng viên cần tạo login trên server này
DECLARE @DanhSach TABLE (MAGV SYSNAME PRIMARY KEY, ROLENAME SYSNAME NOT NULL);
INSERT INTO @DanhSach (MAGV, ROLENAME)
SELECT RTRIM(GV.MAGV), ISNULL(PQ.ROLENAME, N'GIANGVIEN')
FROM dbo.GIAOVIEN AS GV
LEFT JOIN @PhanQuyen AS PQ ON PQ.MAGV = GV.MAGV
WHERE GV.MAKH IN (SELECT K.MAKH FROM dbo.KHOA AS K)   -- GV thuộc cơ sở này
   OR PQ.ROLENAME = N'TRUONG';                         -- TRUONG có mặt ở mọi cơ sở

DECLARE @MAGV SYSNAME, @ROLE SYSNAME, @sql NVARCHAR(MAX);

DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT MAGV, ROLENAME FROM @DanhSach ORDER BY MAGV;
OPEN cur;
FETCH NEXT FROM cur INTO @MAGV, @ROLE;

WHILE @@FETCH_STATUS = 0
BEGIN
    BEGIN TRY
        -- 1. Login cấp server
        IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE [name] = @MAGV)
        BEGIN
            SET @sql = N'CREATE LOGIN ' + QUOTENAME(@MAGV)
                     + N' WITH PASSWORD = ' + QUOTENAME(@MatKhau, '''')
                     + N', DEFAULT_DATABASE = [TN_CSDLPT], CHECK_EXPIRATION = OFF, CHECK_POLICY = OFF;';
            EXEC sp_executesql @sql;
            PRINT N'Đã tạo Login [' + @MAGV + N'].';
        END
        ELSE
            PRINT N'Login [' + @MAGV + N'] đã tồn tại, bỏ qua.';

        -- 2. User trong database, tên = MAGV
        IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE [name] = @MAGV)
        BEGIN
            SET @sql = N'CREATE USER ' + QUOTENAME(@MAGV) + N' FOR LOGIN ' + QUOTENAME(@MAGV) + N';';
            EXEC sp_executesql @sql;
            PRINT N'  Đã tạo User [' + @MAGV + N'].';
        END

        -- 3. Gán role
        IF IS_ROLEMEMBER(@ROLE, @MAGV) <> 1
        BEGIN
            SET @sql = N'ALTER ROLE ' + QUOTENAME(@ROLE) + N' ADD MEMBER ' + QUOTENAME(@MAGV) + N';';
            EXEC sp_executesql @sql;
        END
        PRINT N'  [' + @MAGV + N'] thuộc role ' + @ROLE + N'.';
    END TRY
    BEGIN CATCH
        PRINT N'Lỗi với [' + @MAGV + N']: ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM cur INTO @MAGV, @ROLE;
END

CLOSE cur;
DEALLOCATE cur;
GO

-- Kiểm tra kết quả
SELECT USERNAME = m.[name], ROLENAME = r.[name]
FROM sys.database_role_members AS rm
INNER JOIN sys.database_principals AS r ON rm.role_principal_id   = r.principal_id
INNER JOIN sys.database_principals AS m ON rm.member_principal_id = m.principal_id
WHERE r.[name] IN (N'TRUONG', N'COSO', N'GIANGVIEN')
ORDER BY r.[name], m.[name];
GO
