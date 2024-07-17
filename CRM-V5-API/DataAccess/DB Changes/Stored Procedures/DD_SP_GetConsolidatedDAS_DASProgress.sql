SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_DASProgress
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

-- Calculate counts and percentages of running, on-track, and off-track DAS
WITH RunningDAS AS (
    SELECT
        PD.DASId,
        CASE 
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
            ELSE 'off-track'
        END AS DASProgress
    FROM 
        #ProjectDates PD
    LEFT JOIN 
        #SalesAchieved SA ON PD.DASId = SA.DASId
    WHERE 
        GETDATE() < PD.DasDurationEndDate -- Only consider running DAS
)
SELECT
    COUNT(*) AS TotalRunningDAS,
    SUM(CASE WHEN DASProgress = 'on-track' THEN 1 ELSE 0 END) AS OnTrackDASCount,
    SUM(CASE WHEN DASProgress = 'off-track' THEN 1 ELSE 0 END) AS OffTrackDASCount,
    ROUND(SUM(CASE WHEN DASProgress = 'on-track' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS OnTrackDASPercentage,
    ROUND(SUM(CASE WHEN DASProgress = 'off-track' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS OffTrackDASPercentage
FROM
    RunningDAS;

-- Clean up temp tables
DROP TABLE #ProjectDates;
DROP TABLE #SalesAchieved;
END
GO
