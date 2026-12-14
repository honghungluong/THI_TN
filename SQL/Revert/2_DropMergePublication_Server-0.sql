USE [TN_CSDLPT];
GO

DECLARE @PublicationNameServer1 NVARCHAR(50) = N'Pub_CoSo1';
DECLARE @PublicationNameServer2 NVARCHAR(50) = N'Pub_CoSo2';
DECLARE @PublicationNameServer3 NVARCHAR(50) = N'Pub_TraCuu';

-- 1. Kiểm tra xem Database TN_CSDLPT có đang được bật Merge Replication hay không
IF DATABASEPROPERTYEX(DB_NAME(), 'IsMergePublished') = 1 
   AND OBJECT_ID(N'dbo.sysmergepublications', N'U') IS NOT NULL
BEGIN
    -- Xóa Publication 3 (Pub_TraCuu)
    IF EXISTS (SELECT 1 FROM dbo.sysmergepublications WHERE [name] = @PublicationNameServer3)
    BEGIN
        EXEC sp_dropmergepublication @publication = @PublicationNameServer3;
        PRINT N'Đã xóa publication: ' + @PublicationNameServer3;
    END
    ELSE
    BEGIN
        PRINT N'Publication ' + @PublicationNameServer3 + N' không tồn tại.';
    END;

    -- Xóa Publication 2 (Pub_CoSo2)
    IF EXISTS (SELECT 1 FROM dbo.sysmergepublications WHERE [name] = @PublicationNameServer2)
    BEGIN
        EXEC sp_dropmergepublication @publication = @PublicationNameServer2;
        PRINT N'Đã xóa publication: ' + @PublicationNameServer2;
    END
    ELSE
    BEGIN
        PRINT N'Publication ' + @PublicationNameServer2 + N' không tồn tại.';
    END;

    -- Xóa Publication 1 (Pub_CoSo1)
    IF EXISTS (SELECT 1 FROM dbo.sysmergepublications WHERE [name] = @PublicationNameServer1)
    BEGIN
        EXEC sp_dropmergepublication @publication = @PublicationNameServer1;
        PRINT N'Đã xóa publication: ' + @PublicationNameServer1;
    END
    ELSE
    BEGIN
        PRINT N'Publication ' + @PublicationNameServer1 + N' không tồn tại.';
    END;
END
ELSE
BEGIN
    PRINT N'Database ' + DB_NAME() + N' chưa được cấu hình Merge Replication (IsMergePublished = 0).'
        + CHAR(13) + CHAR(10)
        + N'Bỏ qua thao tác xóa publication.';
END;
GO

