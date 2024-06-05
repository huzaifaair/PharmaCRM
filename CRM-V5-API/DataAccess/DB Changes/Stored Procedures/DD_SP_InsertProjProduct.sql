IF OBJECT_ID('dbo.DD_SP_InsertProjProduct', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertProjProduct
END
GO

CREATE PROCEDURE DD_SP_InsertProjProduct
    @ProjectId INT,
    @ProductId VARCHAR(100),
    @Units DECIMAL(18, 2), 
    @Value DECIMAL(18, 2),
    @SalesLastSixMonthsValue DECIMAL(18, 2) NULL,
    @ProductIdOutput INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_ProjProduct (ProjectId, ProductId, Units, Value,SalesLastSixMonthsValue)
    VALUES (@ProjectId, @ProductId, @Units, @Value,@SalesLastSixMonthsValue);

    SET @ProductIdOutput = SCOPE_IDENTITY(); 
END
GO
