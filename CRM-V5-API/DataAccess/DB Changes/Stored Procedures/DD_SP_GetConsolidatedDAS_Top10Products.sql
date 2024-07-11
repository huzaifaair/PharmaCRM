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
CREATE TABLE #SalesAchieved (
    DASId INT,
    TotalSalesAchieved DECIMAL(18, 2)
);

-- Step 4: Insert sales data into the temp table
INSERT INTO #SalesAchieved (DASId, TotalSalesAchieved)

SELECT 
    PD.DASId,
    ISNULL(SUM(S.Rate), 0) AS TotalSalesAchieved
FROM 
    #ProjectDates PD
JOIN 
    DAS_DD_ProjProduct DP ON PD.ProjectId = DP.ProjectId
JOIN 
    (
        SELECT [3S ProductID], Rate
        FROM SS_Vw_Sales
        WHERE InvoiceDate >= (SELECT MIN(DasDurationStartDate) FROM #ProjectDates)
          AND InvoiceDate <= (SELECT MAX(DasDurationEndDate) FROM #ProjectDates)
    ) S ON S.[3S ProductID] = DP.ProductId
GROUP BY 
    PD.DASId;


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
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
            ELSE 'unsuccessful'
        END AS Outcome
    FROM #ProjectDates PD
    LEFT JOIN #SalesAchieved SA ON PD.DASId = SA.DASId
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
DROP TABLE #SalesAchieved;


END
GO
