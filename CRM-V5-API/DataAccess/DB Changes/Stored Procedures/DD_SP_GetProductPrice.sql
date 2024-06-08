IF OBJECT_ID('dbo.DD_SP_GetProductPrice', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProductPrice
END
GO
--added by : Muhammad Shoaib on 19 April 2024

CREATE PROCEDURE DD_SP_GetProductPrice
	@ProductID VARCHAR(10)
AS
	BEGIN
		SELECT *
		FROM SS_Product_Setup
		WHERE ProductID = @ProductID
		AND FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = @ProductID);
	END
GO
