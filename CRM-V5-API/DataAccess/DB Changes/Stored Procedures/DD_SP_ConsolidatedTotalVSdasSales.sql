IF OBJECT_ID('dbo.DD_SP_ConsolidatedTotalVSdasSales', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_ConsolidatedTotalVSdasSales
END
GO

CREATE PROCEDURE DD_SP_ConsolidatedTotalVSdasSales
	@TrackingStarted DATE,
	@TrackingEnd DATE
AS
BEGIN
	DECLARE @MinDate DATE;
DECLARE @MaxDate DATE;
--get min and max date for filter
select @MinDate = MIN(TRY_PARSE(TrackingRequest AS DATETIME USING 'en-US')),
	   @MaxDate = MAX(TRY_PARSE(TrackingRequest AS DATETIME USING 'en-US')) from DAS_DD_Project
Where TRY_PARSE(TrackingRequest AS DATETIME USING 'en-US') BETWEEN @TrackingStarted AND @TrackingEnd

-- All team products
CREATE TABLE #DASTeamProduct (
    ProductId NVARCHAR(255)
);

INSERT INTO #DASTeamProduct
SELECT DISTINCT ProductID
FROM SS_Employee_Product_AssociationNew 
WHERE TeamID IN (
    SELECT DISTINCT TeamId 
    FROM DAS_DD_DASProject
    WHERE TeamId <> 0 
    AND CreatedOn BETWEEN @MinDate AND @MaxDate
);

-- All DAS products
CREATE TABLE #DASProduct (
    ProductId NVARCHAR(255)
);

INSERT INTO #DASProduct
SELECT DISTINCT ProductId
FROM DAS_DD_ProjProduct PP
INNER JOIN DAS_DD_DASProject DP ON DP.ProjectId = PP.ProjectId 
WHERE PP.ProductId <> 0 
AND DP.CreatedOn BETWEEN @MinDate AND @MaxDate;

-- Get overall sales
CREATE TABLE #DASAssocitedProductSales (
    ProductId NVARCHAR(255),
    TotalSalesAchieved DECIMAL(18, 2),
    InvoiceDate DATE
);

-- Insert sales data into the temporary table for DAS SALES
INSERT INTO #DASAssocitedProductSales
SELECT S.[3S ProductID], SUM(S.Rate), S.InvoiceDate AS TotalSalesAchieved
FROM #TempSalesReportTable S 
WHERE S.InvoiceDate BETWEEN @MinDate AND @MaxDate
GROUP BY S.[3S ProductID], S.InvoiceDate;

-- Aggregate DAS sales by month
CREATE TABLE #DASSalesByMonth (
    SalesMonth DATE,
    TotalSales INT
);

INSERT INTO #DASSalesByMonth
SELECT DATEADD(MONTH, DATEDIFF(MONTH, 0, S.InvoiceDate), 0) AS SalesMonth, 
       CAST(SUM(S.TotalSalesAchieved) AS INT) AS TotalSales
FROM #DASAssocitedProductSales S 
INNER JOIN #DASProduct DP ON S.ProductId = DP.ProductId
GROUP BY DATEADD(MONTH, DATEDIFF(MONTH, 0, S.InvoiceDate), 0);

-- Aggregate team sales by month
CREATE TABLE #TeamSalesByMonth (
    SalesMonth DATE,
    TotalSales INT
);

INSERT INTO #TeamSalesByMonth
SELECT DATEADD(MONTH, DATEDIFF(MONTH, 0, S.InvoiceDate), 0) AS SalesMonth, 
       CAST(SUM(S.TotalSalesAchieved) AS INT) AS TotalSales
FROM #DASAssocitedProductSales S 
INNER JOIN #DASTeamProduct DTP ON S.ProductId = DTP.ProductId
GROUP BY DATEADD(MONTH, DATEDIFF(MONTH, 0, S.InvoiceDate), 0);

-- Combine results
SELECT 
    FORMAT(COALESCE(DAS.SalesMonth, Team.SalesMonth),'MMM') AS SalesMonth,
    COALESCE(DAS.TotalSales, 0) AS DASTotalSales,
    COALESCE(Team.TotalSales, 0) AS TeamTotalSales
FROM #DASSalesByMonth DAS
FULL OUTER JOIN #TeamSalesByMonth Team ON DAS.SalesMonth = Team.SalesMonth
ORDER BY 
    YEAR(COALESCE(DAS.SalesMonth, Team.SalesMonth)),
    MONTH(COALESCE(DAS.SalesMonth, Team.SalesMonth));

-- Drop temporary tables
DROP TABLE #DASTeamProduct;
DROP TABLE #DASProduct;
DROP TABLE #DASAssocitedProductSales;
DROP TABLE #DASSalesByMonth;
DROP TABLE #TeamSalesByMonth;
END
GO
