-- added by : Muhammad Areeb on 06 AUG 2024

IF OBJECT_ID('dbo.DD_SP_GetRateAndUnitsAsync', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRateAndUnitsAsync
END
GO

CREATE PROCEDURE [dbo].[DD_SP_GetRateAndUnitsAsync]
@ProductIds nvarchar(max) = ''
AS
    BEGIN	

	Declare @InvoiceEndDate  Datetime, @InvoiceStartDate Datetime
	CREATE TABLE #ProjectProductstbl ( ProductId NVARCHAR(MAX) )

	INSERT into #ProjectProductstbl 
	SELECT tuple FROM dbo.DD_Fn_split_string(@ProductIds , ',');

	Set @InvoiceEndDate = DATEADD(MONTH,  - 6,GETDATE())
	Set @InvoiceStartDate =  DATEADD(MONTH,  0,GETDATE())

	  SELECT 
		SUM(SS_Vw_Sales.Units) as Units,
		SUM(SS_Vw_Sales.Rate) as Rate,
		MONTH(SS_Vw_Sales.InvoiceDate) as [Month],
		YEAR(SS_Vw_Sales.InvoiceDate) as [Year],
		SS_Product_Setup.ProductID,
		SS_Product_Setup.Product,
		[3S ProductID]
		FROM SS_Vw_Sales
		 JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
		 JOIN #ProjectProductstbl as temp ON SS_Product_Setup.ProductID = temp.ProductId 
		WHERE SS_Vw_Sales.InvoiceDate >= @InvoiceEndDate 
			AND SS_Vw_Sales.InvoiceDate < @InvoiceStartDate
			--AND SS_Product_Setup.ProductID In (Select tuple From dbo.DD_Fn_split_string(@ProductIds , ','))
		GROUP BY 
		MONTH(SS_Vw_Sales.InvoiceDate), 
			YEAR(SS_Vw_Sales.InvoiceDate), 
			SS_Product_Setup.Product,
			SS_Product_Setup.ProductID,
		[3S ProductID]
END
GO