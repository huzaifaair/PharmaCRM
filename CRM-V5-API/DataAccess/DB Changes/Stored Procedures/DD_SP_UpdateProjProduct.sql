-- added by : Muhammad Shoaib on 26 March 2024
IF OBJECT_ID('dbo.DD_SP_UpdateProjProduct', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateProjProduct
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_UpdateProjProduct
	@ProductId VARCHAR(50),
    @Units INT,
    @Value DECIMAL(18, 2),
    @ProjectId INT
AS
BEGIN
	Insert DAS_DD_ProjProduct (ProductId , Units , Value , ProjectId) Values(@ProductId, @Units, @Value, @ProjectId)
END
GO

