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

