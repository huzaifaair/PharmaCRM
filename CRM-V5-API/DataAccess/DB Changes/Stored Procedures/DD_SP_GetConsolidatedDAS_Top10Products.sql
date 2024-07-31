SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_Top10Products
	@DeviationThreshold INT
AS
BEGIN
CREATE TABLE #ProjectDates (
    DASId INT,
    ProjectId INT,
    DasDurationStartDate DATETIMEOFFSET,
    DasDurationEndDate DATETIMEOFFSET
);

-- Step 2: Insert data into the temp table
INSERT INTO #ProjectDates (DASId, ProjectId, DasDurationStartDate, DasDurationEndDate)
SELECT 
    P.DASId,
    P.ProjectId,
    TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
    DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId;

-- Step 3: Create another temp table to store sales data within the date range
-- Create temporary table for product associations
CREATE TABLE #DASProductAccociation (
    ProjectId INT,
    ProductId NVARCHAR(50)
);
INSERT INTO #DASProductAccociation
SELECT DP.ProjectId, PP.ProductId
FROM #ProjectDates DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
Group By DP.ProjectId, PP.ProductId;

-- Create temporary table for product sales
CREATE TABLE #DASAssocitedProductSales (
    ProjectId INT,
    TotalSalesAchieved DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #DASAssocitedProductSales
SELECT DP.ProjectId, SUM(S.Rate) AS TotalSalesAchieved
FROM SS_Vw_Sales S
INNER JOIN #DASProductAccociation DP ON S.[3S ProductID] = DP.ProductId
INNER JOIN #ProjectDates DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;


-- Step 1: Create a temporary table to store product usage details
CREATE TABLE #TopProducts (
    ProductId INT,
    ProductName NVARCHAR(255),
    UsageCount INT,
    TotalDASCount INT,
    SuccessfulDASCount INT,
    UnsuccessfulDASCount INT
);

-- Step 2: Insert data into the temporary table
INSERT INTO #TopProducts (ProductId, ProductName, UsageCount, TotalDASCount, SuccessfulDASCount, UnsuccessfulDASCount)
SELECT TOP 10
    DP.ProductId,
    (select top 1 Product from SS_Product_Setup Where ProductID = DP.ProductId) as ProductName,
    COUNT(*) AS UsageCount,
    COUNT(DISTINCT DAS.DASId) AS TotalDASCount,
    SUM(CASE WHEN D.Outcome = 'successful' THEN 1 ELSE 0 END) AS SuccessfulDASCount,
    SUM(CASE WHEN D.Outcome = 'unsuccessful' THEN 1 ELSE 0 END) AS UnsuccessfulDASCount
FROM 
    DAS_DD_ProjProduct AS DP
JOIN DAS_DD_Project AS P ON DP.ProjectId = P.ProjectId
JOIN DAS_DD_DASProject AS DAS ON DP.ProjectId = DAS.ProjectId 
LEFT JOIN (
    SELECT
        PD.DASId,
        CASE 
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= 5 THEN 'successful'
            ELSE 'unsuccessful'
        END AS Outcome
    FROM #ProjectDates PD
    LEFT JOIN #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId
    WHERE  GETDATE() < PD.DasDurationEndDate  -- Only consider running DAS
) AS D ON D.DASId = DAS.DASId
GROUP BY 
    DP.ProductId
ORDER BY 
    UsageCount DESC;

-- Step 3: Retrieve results from the temporary table
SELECT 
    ProductId,
    ProductName,
    UsageCount,
    TotalDASCount,
    SuccessfulDASCount,
    UnsuccessfulDASCount
FROM 
    #TopProducts;

-- Step 4: Clean up the temporary table
DROP TABLE #TopProducts;
DROP TABLE #ProjectDates;
DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;


END
GO
