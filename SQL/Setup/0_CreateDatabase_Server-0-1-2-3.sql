USE [master];
GO

-- Khai báo tên Database
DECLARE @DatabaseName NVARCHAR(50) = N'TN_CSDLPT';

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE [name] = @DatabaseName)
BEGIN
    DECLARE @sql NVARCHAR(MAX);

    -- Tạo mới Database Name: [TN_CSDLPT]
    SET @sql = N'CREATE DATABASE ' + QUOTENAME(@DatabaseName) + N';';
    EXEC sp_executesql @sql;

    PRINT N'Đã tạo thành công database ' + @DatabaseName + N'.';
END
GO
