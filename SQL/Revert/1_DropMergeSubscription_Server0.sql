USE [TN_CSDLPT];
GO

-- Lấy tên máy vật lý hiện tại
DECLARE @MachineName NVARCHAR(100) = CAST(SERVERPROPERTY('MachineName') AS NVARCHAR(100));

-- Khai báo Database Name
DECLARE @DatabaseName NVARCHAR(50) = N'TN_CSDLPT';

-- Khai báo tên các Subscriber Server
DECLARE @Subscriber1 NVARCHAR(150) = @MachineName + N'\SERVER1';
DECLARE @Subscriber2 NVARCHAR(150) = @MachineName + N'\SERVER2';
DECLARE @Subscriber3 NVARCHAR(150) = @MachineName + N'\SERVER3';

-- 2. Kiểm tra xem database hiện tại đã được bật tính năng Merge Replication hay chưa
IF OBJECT_ID(N'dbo.sysmergesubscriptions', N'U') IS NOT NULL 
   AND OBJECT_ID(N'dbo.sysmergepublications', N'U') IS NOT NULL
BEGIN
    -- Xóa Subscription Pub_TraCuu (Server 3)
    IF EXISTS (
        SELECT 1 
        FROM dbo.sysmergesubscriptions s
        INNER JOIN dbo.sysmergepublications p ON s.pubid = p.pubid
        WHERE p.name = N'Pub_TraCuu' 
          AND s.subscriber_server = @Subscriber3 
          AND s.db_name = @DatabaseName
    )
    BEGIN
        EXEC sys.sp_dropmergesubscription 
            @publication = N'Pub_TraCuu',
            @subscriber = @Subscriber3, 
            @subscriber_db = @DatabaseName;
        PRINT N'Đã xóa Subscription Pub_TraCuu trên ' + @Subscriber3;
    END

    -- Xóa Subscription Pub_CoSo2 (Server 2)
    IF EXISTS (
        SELECT 1 
        FROM dbo.sysmergesubscriptions s
        INNER JOIN dbo.sysmergepublications p ON s.pubid = p.pubid
        WHERE p.name = N'Pub_CoSo2' 
          AND s.subscriber_server = @Subscriber2 
          AND s.db_name = @DatabaseName
    )
    BEGIN
        EXEC sys.sp_dropmergesubscription 
            @publication = N'Pub_CoSo2',
            @subscriber = @Subscriber2, 
            @subscriber_db = @DatabaseName;
        PRINT N'Đã xóa Subscription Pub_CoSo2 trên ' + @Subscriber2;
    END

    -- Xóa Subscription Pub_CoSo1 (Server 1)
    IF EXISTS (
        SELECT 1 
        FROM dbo.sysmergesubscriptions s
        INNER JOIN dbo.sysmergepublications p ON s.pubid = p.pubid
        WHERE p.name = N'Pub_CoSo1' 
          AND s.subscriber_server = @Subscriber1 
          AND s.db_name = @DatabaseName
    )
    BEGIN
        EXEC sys.sp_dropmergesubscription 
            @publication = N'Pub_CoSo1',
            @subscriber = @Subscriber1,
            @subscriber_db = @DatabaseName;
        PRINT N'Đã xóa Subscription Pub_CoSo1 trên ' + @Subscriber1;
    END
END
ELSE
BEGIN
    PRINT N'Database ' + @DatabaseName + N' chưa cấu hình Merge Replication (bảng sysmergesubscriptions chưa tồn tại).' 
    + CHAR(13) + CHAR(10) 
    + N'Bỏ qua thao tác xóa subscription.';
END
GO