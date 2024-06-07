-- added by : Muhammad Shoaib on 25 March 2024

IF OBJECT_ID('dbo.DD_SP_UpdateProject', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateProject
END
GO

CREATE PROCEDURE dbo.DD_SP_UpdateProject
    @TerritoryId INT,
    @SPO_Name NVARCHAR(100),   
    @ProjectId INT
AS
BEGIN
    
	UPDATE DAS_DD_Project
    SET SPO_Name = @SPO_Name,
        TerritoryId = @TerritoryId      
    WHERE ProjectId = @ProjectId;
END
GO
