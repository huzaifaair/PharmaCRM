IF OBJECT_ID('dbo.DD_SP_InsertCompetitorProduct', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertCompetitorProduct
END
GO

CREATE PROCEDURE DD_SP_InsertCompetitorProduct

    @ProductId varchar(50),
    @ProductName NVARCHAR(100),
    @Units decimal(18,2),
    @ProjectId int  
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM DAS_DD_Project WHERE ProjectId = @ProjectId)
    BEGIN
        INSERT INTO DAS_DD_CompetitorProduct (ProductId, ProductName, Units, projectId)
        VALUES (@ProductId, @ProductName, @Units, @ProjectId);
    END
    ELSE
    BEGIN
        RAISERROR('Invalid ProjectId', 16, 1);
        RETURN;
    END
END;
GO