-- added by : Muhammad Shoaib on 26 March 2024

IF OBJECT_ID('dbo.DD_SP_UpdateCompetitorProduct', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateCompetitorProduct
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_UpdateCompetitorProduct
  @NewProductId VARCHAR(50),
  @NewProductName VARCHAR(255),
  @NewUnits DECIMAL(18, 2),
  @NewProjectId INT
AS
BEGIN
	Insert DAS_DD_CompetitorProduct (ProductId , ProductName ,  Units , projectId) Values(@NewProductId , @NewProductName, @NewUnits, @NewProjectId) 

END
GO

