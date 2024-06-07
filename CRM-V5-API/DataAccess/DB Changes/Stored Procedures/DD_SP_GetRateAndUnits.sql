-- added by : Muhammad Areeb on 17 April 2024

IF OBJECT_ID('dbo.DD_SP_GetRateAndUnits', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRateAndUnits
END
GO

CREATE PROCEDURE DD_SP_GetRateAndUnits
	@productId varchar(10)
AS
    BEGIN	
	  SELECT 
		SUM(Units) as Units,
		SUM(Rate) as Rate,
		MONTH(InvoiceDate) as [Month],
		YEAR(InvoiceDate) as [Year],
		SS_Product_Setup.ProductID,
		SS_Product_Setup.Product
		FROM 
			SS_Vw_Sales
		LEFT JOIN 
			SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
		WHERE 
			InvoiceDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 6, 0) 
		AND InvoiceDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
		AND [3S ProductID] = @productId
		GROUP BY 
		MONTH(InvoiceDate), 
			YEAR(InvoiceDate), 
			SS_Product_Setup.Product,
			SS_Product_Setup.ProductID
		UNION ALL
		SELECT 
			0 AS Units,
			0 AS Rate,
			Null as [Month],
			Null AS [Year],
			ProductID,
			Product
		FROM 
			SS_Product_Setup
		WHERE 
			ProductID = @productId
			AND NOT EXISTS (
				SELECT 1
				FROM SS_Vw_Sales
				JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
				WHERE 
					InvoiceDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 6, 0) 
					AND InvoiceDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
					AND [3S ProductID] = @productId
			)
			AND FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID =@productId)					
END
GO

