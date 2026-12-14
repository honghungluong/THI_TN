-- =============================================================================
-- XÓA 3 ROLE: TRUONG, COSO, GIANGVIEN
-- Chạy trên  : SERVER1, SERVER2, SERVER3 (từng server một)
-- Đảo ngược  : 8_PhanQuyen_Server-1.sql / 8_PhanQuyen_Server-2.sql / 8_PhanQuyen_Server-3.sql
--
-- Các bước cho mỗi role:
--   1. Gỡ tất cả thành viên (user giảng viên) ra khỏi role.
--      User và Login của giảng viên KHÔNG bị xóa.
--   2. Chuyển quyền sở hữu schema (nếu role đang sở hữu schema nào) về dbo.
--   3. Gỡ role ra khỏi các role cố định (db_owner, db_datareader, ...).
--   4. DROP ROLE. Các quyền đã GRANT cho role (BODE, GIAOVIEN_DANGKY,
--      SP_DANGNHAP, ...) tự động bị xóa theo role.
--
-- Script chạy lại nhiều lần được: role không tồn tại thì bỏ qua.
-- Role SINHVIEN KHÔNG bị đụng tới.
-- =============================================================================
USE [TN_CSDLPT];
GO

DECLARE @Roles TABLE (RoleName SYSNAME PRIMARY KEY);
INSERT INTO @Roles (RoleName) VALUES (N'TRUONG'), (N'COSO'), (N'GIANGVIEN');

DECLARE @role SYSNAME, @name SYSNAME, @sql NVARCHAR(MAX);

DECLARE cur_role CURSOR LOCAL FAST_FORWARD FOR
    SELECT RoleName FROM @Roles;

OPEN cur_role;
FETCH NEXT FROM cur_role INTO @role;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF DATABASE_PRINCIPAL_ID(@role) IS NULL
       OR NOT EXISTS (SELECT 1 FROM sys.database_principals
                      WHERE [name] = @role AND [type] = 'R')
    BEGIN
        PRINT N'Role [' + @role + N'] không tồn tại, bỏ qua.';
    END
    ELSE
    BEGIN
        BEGIN TRY
            -- 1. Gỡ các thành viên ra khỏi role
            DECLARE cur_mem CURSOR LOCAL FAST_FORWARD FOR
                SELECT m.[name]
                FROM sys.database_role_members AS rm
                INNER JOIN sys.database_principals AS r ON rm.role_principal_id   = r.principal_id
                INNER JOIN sys.database_principals AS m ON rm.member_principal_id = m.principal_id
                WHERE r.[name] = @role;
            OPEN cur_mem;
            FETCH NEXT FROM cur_mem INTO @name;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                SET @sql = N'ALTER ROLE ' + QUOTENAME(@role) + N' DROP MEMBER ' + QUOTENAME(@name) + N';';
                EXEC sp_executesql @sql;
                PRINT N'  Đã gỡ [' + @name + N'] khỏi role [' + @role + N'].';
                FETCH NEXT FROM cur_mem INTO @name;
            END
            CLOSE cur_mem;
            DEALLOCATE cur_mem;

            -- 2. Chuyển quyền sở hữu schema (nếu có) về dbo
            DECLARE cur_sch CURSOR LOCAL FAST_FORWARD FOR
                SELECT s.[name]
                FROM sys.schemas AS s
                WHERE s.principal_id = DATABASE_PRINCIPAL_ID(@role);
            OPEN cur_sch;
            FETCH NEXT FROM cur_sch INTO @name;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                SET @sql = N'ALTER AUTHORIZATION ON SCHEMA::' + QUOTENAME(@name) + N' TO [dbo];';
                EXEC sp_executesql @sql;
                PRINT N'  Đã chuyển schema [' + @name + N'] về dbo.';
                FETCH NEXT FROM cur_sch INTO @name;
            END
            CLOSE cur_sch;
            DEALLOCATE cur_sch;

            -- 3. Gỡ role ra khỏi các role cố định / role khác
            DECLARE cur_par CURSOR LOCAL FAST_FORWARD FOR
                SELECT r.[name]
                FROM sys.database_role_members AS rm
                INNER JOIN sys.database_principals AS r ON rm.role_principal_id = r.principal_id
                WHERE rm.member_principal_id = DATABASE_PRINCIPAL_ID(@role);
            OPEN cur_par;
            FETCH NEXT FROM cur_par INTO @name;
            WHILE @@FETCH_STATUS = 0
            BEGIN
                SET @sql = N'ALTER ROLE ' + QUOTENAME(@name) + N' DROP MEMBER ' + QUOTENAME(@role) + N';';
                EXEC sp_executesql @sql;
                PRINT N'  Đã gỡ role [' + @role + N'] khỏi [' + @name + N'].';
                FETCH NEXT FROM cur_par INTO @name;
            END
            CLOSE cur_par;
            DEALLOCATE cur_par;

            -- 4. Xóa role
            SET @sql = N'DROP ROLE ' + QUOTENAME(@role) + N';';
            EXEC sp_executesql @sql;
            PRINT N'Đã xóa role [' + @role + N'] thành công.';
        END TRY
        BEGIN CATCH
            IF CURSOR_STATUS('local', 'cur_mem') >= -1 BEGIN CLOSE cur_mem; DEALLOCATE cur_mem; END
            IF CURSOR_STATUS('local', 'cur_sch') >= -1 BEGIN CLOSE cur_sch; DEALLOCATE cur_sch; END
            IF CURSOR_STATUS('local', 'cur_par') >= -1 BEGIN CLOSE cur_par; DEALLOCATE cur_par; END
            PRINT N'Lỗi khi xóa role [' + @role + N']: ' + ERROR_MESSAGE();
        END CATCH
    END

    FETCH NEXT FROM cur_role INTO @role;
END

CLOSE cur_role;
DEALLOCATE cur_role;
GO

-- Kiểm tra lại: kết quả rỗng là đã xóa hết
SELECT [name], [type_desc]
FROM sys.database_principals
WHERE [name] IN (N'TRUONG', N'COSO', N'GIANGVIEN');
GO
