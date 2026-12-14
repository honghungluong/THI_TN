-- =============================================================================
-- XÓA LOGIN SINHVIEN Ở CẤP SERVER
-- Chạy trên  : SERVER0, SERVER1, SERVER2 (từng server một), bằng tài khoản sysadmin (sa)
-- Đảo ngược  : phần tạo Login SINHVIEN trong 8_PhanQuyen_Server-0/-1/-2.sql
--              (SERVER3 không tạo Login SINHVIEN nên không cần chạy)
-- =============================================================================
USE [master];
GO

-- Khai báo tên Server-Login 'SINHVIEN'
DECLARE @login sysname = N'SINHVIEN';

DECLARE @kill_sql NVARCHAR(MAX) = N'';

-- Ngắt các phiên kết nối đang mở bởi Server-Login SINHVIEN (nếu có) để tránh lỗi không xóa được
SELECT @kill_sql += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N'; '
FROM sys.dm_exec_sessions
WHERE login_name = @login
AND session_id <> @@SPID
AND session_id > 50;

IF @kill_sql <> N''
BEGIN
    BEGIN TRY
        EXEC sp_executesql @kill_sql;
        PRINT N'Đã ngắt toàn bộ phiên kết nối của login [' + @login + N'].';
    END TRY
    BEGIN CATCH
        PRINT N'Cảnh báo khi ngắt session: ' + ERROR_MESSAGE();
    END CATCH
END
ELSE
BEGIN
    PRINT N'Không có phiên kết nối nào khác cần ngắt.';
END

-- Kiểm tra sự tồn tại và xóa Server-Login
IF EXISTS (SELECT 1 FROM sys.server_principals WHERE [name] = @login)
BEGIN
    DECLARE @drop_sql NVARCHAR(MAX) = N'DROP LOGIN ' + QUOTENAME(@login) + N';';
    
    BEGIN TRY
        EXEC sp_executesql @drop_sql;
        PRINT N'Đã xóa Server Login [' + @login + N'] thành công.';
    END TRY
    BEGIN CATCH
        PRINT N'Lỗi khi xóa Login: ' + ERROR_MESSAGE();
    END CATCH
END
ELSE
BEGIN
    PRINT N'Login [' + @login + N'] không tồn tại trên server.';
END;
GO
