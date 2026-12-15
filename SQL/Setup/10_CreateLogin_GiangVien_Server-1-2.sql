-- =============================================================================
-- TẠO LOGIN BAN ĐẦU CHO GIẢNG VIÊN (dữ liệu mẫu)
-- Chạy trên  : SERVER1 và SERVER2 (từng server một), bằng tài khoản sysadmin (sa)
-- Chạy sau   : 8_PhanQuyen_Server-1.sql / 8_PhanQuyen_Server-2.sql (cần có sẵn các Role)
--
-- Quy ước tài khoản (xem thêm GUIDES.MD, mục "Quy ước tài khoản"):
--   + TR001      : Trường (role TRUONG), MAKH = NULL -> có login trên CẢ 2 server.
--   + CS<n><xx>  : nhân viên cơ sở n, số xx (CS101 = Cơ sở 1 nhân viên 01,
--                  CS201 = Cơ sở 2 nhân viên 01), MAKH = NULL, role COSO,
--                  chỉ có login trên server của cơ sở n (so với COSO.MACS của server).
--   + Giảng viên : MAGV có MAKH thuộc khoa của cơ sở này, role GIANGVIEN.
--   + Sinh viên  : dùng chung login SINHVIEN (8_PhanQuyen_Server-X.sql).
--
-- Cách làm: quét bảng GIAOVIEN trên server đang chạy theo quy ước trên; với
-- mỗi người: tạo Login (tên = MAGV), tạo User (tên = MAGV, đúng quy ước của
-- SP_DANGNHAP), gán đúng 1 role và gỡ khỏi các role TRUONG/COSO/GIANGVIEN khác
-- (để chạy lại sau khi đổi quy ước thì role cũ được sửa lại).
--
-- Muốn chỉ định role riêng cho ai thì thêm vào bảng @PhanQuyen.
-- Mật khẩu mặc định cho tất cả: @MatKhau = 123 (đổi lại khi demo nếu cần).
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

-- Chỉ định role riêng (ưu tiên hơn quy ước bên dưới)
DECLARE @PhanQuyen TABLE (MAGV CHAR(8) PRIMARY KEY, ROLENAME SYSNAME NOT NULL);
INSERT INTO @PhanQuyen (MAGV, ROLENAME) VALUES
    ('TR001', N'TRUONG');

-- Cơ sở của server này (bảng COSO ở mỗi site chỉ có cơ sở của nó, vd 'CS1')
DECLARE @MACS NCHAR(3) = (SELECT TOP 1 RTRIM(MACS) FROM dbo.COSO);

-- Danh sách cần tạo login trên server này
DECLARE @DanhSach TABLE (MAGV SYSNAME PRIMARY KEY, ROLENAME SYSNAME NOT NULL);
INSERT INTO @DanhSach (MAGV, ROLENAME)
SELECT RTRIM(GV.MAGV),
       CASE WHEN PQ.ROLENAME IS NOT NULL THEN PQ.ROLENAME
            WHEN GV.MAKH IS NULL AND GV.MAGV LIKE 'CS[0-9][0-9][0-9]%' THEN N'COSO'
            ELSE N'GIANGVIEN' END
FROM dbo.GIAOVIEN AS GV
LEFT JOIN @PhanQuyen AS PQ ON PQ.MAGV = GV.MAGV
WHERE PQ.ROLENAME = N'TRUONG'                                  -- TRUONG có mặt ở mọi cơ sở
   OR (GV.MAKH IS NULL AND GV.MAGV LIKE 'CS[0-9][0-9][0-9]%'   -- nhân viên của cơ sở này
       AND N'CS' + SUBSTRING(GV.MAGV, 3, 1) = @MACS)
   OR GV.MAKH IN (SELECT K.MAKH FROM dbo.KHOA AS K);           -- giảng viên thuộc cơ sở này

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

        -- 3. Gán role: gỡ khỏi role TRUONG/COSO/GIANGVIEN khác (nếu có), rồi thêm vào role đúng
        DECLARE @RoleKhac SYSNAME;
        DECLARE curRole CURSOR LOCAL FAST_FORWARD FOR
            SELECT R FROM (VALUES (N'TRUONG'), (N'COSO'), (N'GIANGVIEN')) AS X(R)
            WHERE R <> @ROLE AND IS_ROLEMEMBER(R, @MAGV) = 1;
        OPEN curRole;
        FETCH NEXT FROM curRole INTO @RoleKhac;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @sql = N'ALTER ROLE ' + QUOTENAME(@RoleKhac) + N' DROP MEMBER ' + QUOTENAME(@MAGV) + N';';
            EXEC sp_executesql @sql;
            PRINT N'  Đã gỡ [' + @MAGV + N'] khỏi role ' + @RoleKhac + N'.';
            FETCH NEXT FROM curRole INTO @RoleKhac;
        END
        CLOSE curRole;
        DEALLOCATE curRole;

        IF ISNULL(IS_ROLEMEMBER(@ROLE, @MAGV), 0) <> 1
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
