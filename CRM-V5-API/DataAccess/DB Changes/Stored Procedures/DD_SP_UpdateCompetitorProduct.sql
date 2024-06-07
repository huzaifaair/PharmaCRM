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
	UPDATE DAS_DD_CompetitorProduct
    SET ProductId = @NewProductId,
        ProductName = @NewProductName,
        Units = @NewUnits,
        projectId = @NewProjectId
    WHERE Id = @NewProductId;
END
GO

