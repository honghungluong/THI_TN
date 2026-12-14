USE [master];
GO

DECLARE @DatabaseName NVARCHAR(50) = N'TN_CSDLPT';

IF EXISTS (SELECT 1 FROM sys.databases WHERE [name] = @DatabaseName)
BEGIN
    DECLARE @sql NVARCHAR(MAX);

	BEGIN TRY
        -- sp_removedbreplication gỡ bỏ sạch sẽ toàn bộ đối tượng replication (Publications, Subscriptions, cờ đánh dấu)
        EXEC sp_removedbreplication @dbname = N'TN_CSDLPT';
        PRINT N'Đã hủy bỏ trạng thái replication của database TN_CSDLPT.';
    END TRY
    BEGIN CATCH
        PRINT N'Cảnh báo khi gỡ replication: ' + ERROR_MESSAGE();
    END CATCH

    -- 1. Ngắt kết nối các phiên đang hoạt động bằng Dynamic SQL
    SET @sql = N'ALTER DATABASE ' + QUOTENAME(@DatabaseName) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE;';
    EXEC sp_executesql @sql;

    -- 2. Xóa Database bằng Dynamic SQL
    SET @sql = N'DROP DATABASE ' + QUOTENAME(@DatabaseName) + N';';
    EXEC sp_executesql @sql;

    PRINT N'Đã xóa database ' + @DatabaseName + N' thành công.';
END
ELSE
BEGIN
    PRINT N'Database ' + @DatabaseName + N' không tồn tại.';
END
GO
