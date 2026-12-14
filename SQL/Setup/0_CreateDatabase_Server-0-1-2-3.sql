/*
  THỰC THI TRÊN: Server 0, Server 1, Server 2, Server 3 (chạy lần lượt trên cả 4 server)
  - Server 0: server gốc (Publisher), sau đó chạy tiếp 1_Initialize_Structure_and_Data_Server-0.sql
  - Server 1, 2, 3: các server phân mảnh (Subscriber), cần có sẵn database TN_CSDLPT trước khi tạo Subscription
  Thứ tự: đây là bước đầu tiên của Setup.
*/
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
