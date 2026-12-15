-- =============================================================================
-- XÓA LOGIN GIẢNG VIÊN (đảo ngược 10_CreateLogin_GiangVien_Server-1-2.sql)
-- Chạy trên  : SERVER1 và SERVER2 (từng server một), bằng tài khoản sysadmin (sa)
-- Nên chạy   : TRƯỚC 4_DropDatabase (để còn đọc được bảng GIAOVIEN và role).
--              Nếu database đã bị xóa, script vẫn tìm login theo default database.
--
-- Login bị xóa là login SQL (không phải sysadmin, không phải SINHVIEN) thỏa 1 trong:
--   + Có user trong [TN_CSDLPT] thuộc role TRUONG / COSO / GIANGVIEN
--   + Tên login trùng MAGV trong bảng GIAOVIEN
--   + Default database là [TN_CSDLPT]
-- Gồm cả TR001, nhân viên cơ sở CS<n><xx> (CS101, CS201, ...) và giảng viên.
-- Login SINHVIEN do 0_DropServerLogin.sql xử lý riêng.
--
-- Các bước cho mỗi login:
--   1. Ngắt các phiên kết nối đang mở của login.
--   2. Xóa user tương ứng trong [TN_CSDLPT] (nếu database còn).
--   3. DROP LOGIN.
-- Script chạy lại nhiều lần được.
-- =============================================================================
USE [master];
GO

SET NOCOUNT ON;

DECLARE @DanhSach TABLE (TENLOGIN SYSNAME PRIMARY KEY);

-- Nguồn 1 + 2: đọc từ database (nếu còn)
IF DB_ID(N'TN_CSDLPT') IS NOT NULL
BEGIN
    INSERT INTO @DanhSach (TENLOGIN)
    SELECT DISTINCT sp.[name]
    FROM [TN_CSDLPT].sys.database_role_members AS rm
    INNER JOIN [TN_CSDLPT].sys.database_principals AS r ON rm.role_principal_id   = r.principal_id
    INNER JOIN [TN_CSDLPT].sys.database_principals AS m ON rm.member_principal_id = m.principal_id
    INNER JOIN sys.server_principals AS sp ON sp.[sid] = m.[sid]
    WHERE r.[name] IN (N'TRUONG', N'COSO', N'GIANGVIEN');

    IF OBJECT_ID(N'[TN_CSDLPT].dbo.GIAOVIEN', N'U') IS NOT NULL
        INSERT INTO @DanhSach (TENLOGIN)
        SELECT sp.[name]
        FROM sys.server_principals AS sp
        WHERE sp.[name] IN (SELECT RTRIM(MAGV) FROM [TN_CSDLPT].dbo.GIAOVIEN)
          AND sp.[name] NOT IN (SELECT TENLOGIN FROM @DanhSach);
END

-- Nguồn 3: login có default database là TN_CSDLPT
INSERT INTO @DanhSach (TENLOGIN)
SELECT sp.[name]
FROM sys.server_principals AS sp
WHERE sp.[type] = 'S'
  AND sp.default_database_name = N'TN_CSDLPT'
  AND sp.[name] NOT IN (SELECT TENLOGIN FROM @DanhSach);

-- Không bao giờ xóa: sa, SINHVIEN, login hệ thống, thành viên sysadmin
DELETE FROM @DanhSach
WHERE TENLOGIN IN (N'sa', N'SINHVIEN')
   OR TENLOGIN LIKE N'##%'
   OR IS_SRVROLEMEMBER(N'sysadmin', TENLOGIN) = 1
   OR TENLOGIN = SUSER_SNAME();

IF NOT EXISTS (SELECT 1 FROM @DanhSach)
    PRINT N'Không có login giảng viên nào cần xóa.';

DECLARE @login SYSNAME, @sql NVARCHAR(MAX);

DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT TENLOGIN FROM @DanhSach ORDER BY TENLOGIN;
OPEN cur;
FETCH NEXT FROM cur INTO @login;

WHILE @@FETCH_STATUS = 0
BEGIN
    BEGIN TRY
        -- 1. Ngắt phiên kết nối
        SET @sql = N'';
        SELECT @sql += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N'; '
        FROM sys.dm_exec_sessions
        WHERE login_name = @login AND session_id <> @@SPID;
        IF @sql <> N''
        BEGIN
            EXEC sp_executesql @sql;
            PRINT N'Đã ngắt phiên kết nối của [' + @login + N'].';
        END

        -- 2. Xóa user trong TN_CSDLPT (gỡ khỏi role trước)
        IF DB_ID(N'TN_CSDLPT') IS NOT NULL
        BEGIN
            SET @sql = N'
                USE [TN_CSDLPT];
                DECLARE @u SYSNAME = (SELECT dp.[name] FROM sys.database_principals AS dp
                                      WHERE dp.[sid] = SUSER_SID(@login) AND dp.[type] = ''S'');
                IF @u IS NOT NULL
                BEGIN
                    DECLARE @r SYSNAME, @s NVARCHAR(MAX);
                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR
                        SELECT r.[name] FROM sys.database_role_members AS rm
                        INNER JOIN sys.database_principals AS r ON rm.role_principal_id = r.principal_id
                        WHERE rm.member_principal_id = DATABASE_PRINCIPAL_ID(@u);
                    OPEN c; FETCH NEXT FROM c INTO @r;
                    WHILE @@FETCH_STATUS = 0
                    BEGIN
                        SET @s = N''ALTER ROLE '' + QUOTENAME(@r) + N'' DROP MEMBER '' + QUOTENAME(@u) + N'';'';
                        EXEC sp_executesql @s;
                        FETCH NEXT FROM c INTO @r;
                    END
                    CLOSE c; DEALLOCATE c;
                    SET @s = N''DROP USER '' + QUOTENAME(@u) + N'';'';
                    EXEC sp_executesql @s;
                    PRINT N''  Đã xóa User ['' + @u + N''] trong TN_CSDLPT.'';
                END';
            EXEC sp_executesql @sql, N'@login SYSNAME', @login = @login;
        END

        -- 3. Xóa login
        IF EXISTS (SELECT 1 FROM sys.server_principals WHERE [name] = @login)
        BEGIN
            SET @sql = N'DROP LOGIN ' + QUOTENAME(@login) + N';';
            EXEC sp_executesql @sql;
            PRINT N'Đã xóa Login [' + @login + N'].';
        END
    END TRY
    BEGIN CATCH
        PRINT N'Lỗi với login [' + @login + N']: ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM cur INTO @login;
END

CLOSE cur;
DEALLOCATE cur;
GO

-- Kiểm tra: chỉ còn login hệ thống / sa / SINHVIEN
SELECT [name], [type_desc], [default_database_name]
FROM sys.server_principals
WHERE [type] = 'S' AND [name] NOT LIKE N'##%'
ORDER BY [name];
GO
