-- =============================================================================
-- Chạy trên  : SERVER0 (server gốc / Publisher)
-- Chạy sau   : các file 3_* (publication + subscription)
-- Nội dung   : chạy Snapshot Agent cho Pub_CoSo1, Pub_CoSo2, Pub_TraCuu
-- =============================================================================
USE [TN_CSDLPT];
GO

EXEC sp_startpublication_snapshot 
    @publication = N'Pub_CoSo1';
GO

EXEC sp_startpublication_snapshot 
    @publication = N'Pub_CoSo2';
GO

EXEC sp_startpublication_snapshot 
    @publication = N'Pub_TraCuu';
GO

