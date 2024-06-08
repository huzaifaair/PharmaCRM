IF OBJECT_ID('dbo.DD_SP_GetUnitsAndRate', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUnitsAndRate
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetUnitsAndRate
 @ProductId varchar(max)
AS
BEGIN
	SELECT * FROM SS_Vw_Sales WHERE [3S ProductID] = @ProductId AND InvoiceDate = (SELECT MAX(InvoiceDate) FROM SS_Vw_Sales  WHERE [3S ProductID] = @ProductId);
END
GO