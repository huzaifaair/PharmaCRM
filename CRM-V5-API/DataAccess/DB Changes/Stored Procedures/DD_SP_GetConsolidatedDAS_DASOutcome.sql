SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_DASOutcome
	@DeviationThreshold INT
AS
BEGIN
-- Step 1: Create a temp table to store project dates and necessary details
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

  -- Create index on #SalesAchieved
    CREATE INDEX idx_DASId ON #SalesAchieved (DASId);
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

-- Calculate counts and percentages of completed, successful, and failed DAS
WITH CompletedDAS AS (
    SELECT
        PD.DASId,
        CASE 
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
            ELSE 'unsuccessful'
        END AS DASOutcome
    FROM 
        #ProjectDates PD
    LEFT JOIN 
        #SalesAchieved SA ON PD.DASId = SA.DASId
    WHERE 
        GETDATE() >= PD.DasDurationEndDate -- Only consider completed DAS
)
SELECT
     COUNT(*) AS TotalCompletedDAS,
    SUM(CASE WHEN DASOutcome = 'successful' THEN 1 ELSE 0 END) AS SuccessfulDASCount,
    SUM(CASE WHEN DASOutcome = 'unsuccessful' THEN 1 ELSE 0 END) AS UnsuccessfulDASCount,
    ROUND(SUM(CASE WHEN DASOutcome = 'successful' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS SuccessfulDASPercentage,
    ROUND(SUM(CASE WHEN DASOutcome = 'unsuccessful' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS UnsuccessfulDASPercentage
FROM
    CompletedDAS;

-- Clean up temp tables
DROP TABLE #ProjectDates;
DROP TABLE #SalesAchieved;

END
GO
