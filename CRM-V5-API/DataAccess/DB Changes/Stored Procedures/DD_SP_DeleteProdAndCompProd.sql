-- added by : Muhammad Areeb on 13 Aug 2024

IF OBJECT_ID('dbo.DD_SP_DeleteProdAndCompProd', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DeleteProdAndCompProd
END
GO

CREATE PROCEDURE dbo.DD_SP_DeleteProdAndCompProd   
    @ProjectId INT
AS
BEGIN
    
	Delete DAS_DD_ProjProduct WHERE ProjectId = @ProjectId;
	Delete DAS_DD_CompetitorProduct WHERE ProjectId = @ProjectId;
END
GO
