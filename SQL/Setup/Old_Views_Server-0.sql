-- =============================================================================
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Ghi chú    : bản cũ của v_GetCoSo, đã được thay bằng 5_CreateViews_Server-0.sql
-- =============================================================================
USE [TN_CSDLPT];
GO

IF OBJECT_ID(N'dbo.v_GetCoSo', N'V') IS NOT NULL
    DROP VIEW dbo.v_GetCoSo;
GO

CREATE VIEW dbo.v_GetCoSo
AS 
SELECT 
    PUBS.[description] AS TENCS, 
    SUBS.[subscriber_server] AS TENSERVER
FROM dbo.sysmergepublications AS PUBS
INNER JOIN dbo.sysmergesubscriptions AS SUBS 
    ON PUBS.pubid = SUBS.pubid 
   AND PUBS.publisher <> SUBS.subscriber_server;
GO