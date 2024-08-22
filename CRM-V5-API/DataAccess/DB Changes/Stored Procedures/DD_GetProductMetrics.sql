CREATE PROCEDURE DD_GetProductMetrics
(
    @ProjectId INT
)
AS
BEGIN
    -- Step 1: Declare necessary variables
    DECLARE @LastMonthDate DATE = DATEADD(MONTH, -1, GETDATE());
    DECLARE @LastMonth INT = MONTH(@LastMonthDate);
    DECLARE @LastYear INT = YEAR(@LastMonthDate);

    -- Step 2: Create a temporary table to hold ProductId
    CREATE TABLE #ProductIds (
        ProductId NVARCHAR(50),
        Unit INT,
        Rate INT,
        ProductName NVARCHAR(MAX) -- Use NVARCHAR(MAX) to accommodate long comma-separated lists
    );

    -- Step 3: Insert ProductId, Unit, Rate, and aggregated ProductName into the temporary table
    INSERT INTO #ProductIds (ProductId, Unit, Rate, ProductName)
    SELECT pp.ProductId, pp.Units, pp.Value, STRING_AGG(cp.ProductName, ', ') AS ProductName
    FROM DAS_DD_ProjProduct pp
    LEFT JOIN DAS_DD_CompetitorProduct cp ON pp.ProjectId = cp.ProjectId AND pp.ProductId = cp.ProductId
    WHERE pp.ProjectId = @ProjectId
    GROUP BY pp.ProductId, pp.Units, pp.Value;
		
    -- Step 3: Create a temporary table to hold the results from the stored procedure
    CREATE TABLE #RateAndUnits (
        Unit INT,
        Rate DECIMAL(18,2),
        [Month] INT,
        [Year] INT,
        ProductId NVARCHAR(255),
        Product NVARCHAR(255),
        ProductName NVARCHAR(255)
    );

    -- Step 4: Loop through each ProductId and execute the stored procedure
    DECLARE @ProductId NVARCHAR(50);

    DECLARE product_cursor CURSOR FOR
    SELECT ProductId FROM #ProductIds;

    OPEN product_cursor;

    FETCH NEXT FROM product_cursor INTO @ProductId;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        INSERT INTO #RateAndUnits (Unit, Rate, [Month], [Year], ProductId, Product, ProductName)
        --EXEC DD_SP_GetRateAndUnits @ProductId;
		SELECT SUM(SS_Vw_Sales.Units) as Units, SUM(SS_Vw_Sales.Rate) as Rate, MONTH(SS_Vw_Sales.InvoiceDate) as [Month],
		YEAR(SS_Vw_Sales.InvoiceDate) as [Year], SS_Product_Setup.ProductID, SS_Product_Setup.Product, [3S ProductID]
		FROM SS_Vw_Sales
		JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
		WHERE SS_Vw_Sales.InvoiceDate >= DATEADD(MONTH,  - 6,GETDATE()) AND SS_Vw_Sales.InvoiceDate < DATEADD(MONTH,  0,GETDATE()) 
		AND [3S ProductID] = @productId GROUP BY 
		 MONTH(SS_Vw_Sales.InvoiceDate), YEAR(SS_Vw_Sales.InvoiceDate), SS_Product_Setup.Product, SS_Product_Setup.ProductID, [3S ProductID]
        FETCH NEXT FROM product_cursor INTO @ProductId;
    END;

    CLOSE product_cursor;
    DEALLOCATE product_cursor;

    -- Step 5: Compute the required metrics for each product
    SELECT 
        p.ProductId,
        ru.Product,
        ISNULL(SUM(CASE WHEN ru.Month = @LastMonth AND ru.Year = @LastYear THEN ru.Unit END), 0) AS LastMnthUnit,
        ISNULL(SUM(CASE WHEN ru.Month = @LastMonth AND ru.Year = @LastYear THEN ru.Rate END), 0) AS LastMnthRate,
        ISNULL(SUM(ru.Unit) / 6, 0) AS LastSixMnthAvgUnit,
        ISNULL(CONVERT(INT, SUM(ru.Rate) / 6), 0) AS LastSixMnthAvgRate,
        ISNULL(SUM(p.Unit), 0) AS ExpectedSalesUnit,
        ISNULL(SUM(p.Rate), 0) AS ExpectedSalesRate,
		p.ProductName As CompetitorProducts 
    FROM #ProductIds p
    LEFT JOIN #RateAndUnits ru ON p.ProductId = ru.ProductId
    WHERE 
        ru.[Month] >= MONTH(DATEADD(MONTH, -6, GETDATE())) 
        AND ru.[Year] = YEAR(GETDATE())
    GROUP BY p.ProductId, ru.Product,p.ProductName;

    -- Step 6: Clean up temporary tables
    DROP TABLE #ProductIds;
    DROP TABLE #RateAndUnits;
END;
GO
