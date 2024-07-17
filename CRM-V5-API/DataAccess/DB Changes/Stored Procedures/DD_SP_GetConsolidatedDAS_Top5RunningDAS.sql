SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_Top5RunningDAS
	@DeviationThreshold INT
AS
BEGIN
-- Step 1: Create a temp table to store project dates and necessary details
CREATE TABLE #ProjectDates (
    DASId INT,
    DASCode NVARCHAR(255),
    ProjectId INT,
    CreatedBy NVARCHAR(255),
    CreatedByRole NVARCHAR(255),
    Team NVARCHAR(255),
    Region NVARCHAR(255),
    District NVARCHAR(255),
    Territory NVARCHAR(255),
    Doctor NVARCHAR(255),
    Speciality NVARCHAR(255),
    Honorarium DECIMAL(18, 2),
    HonorariumRatio DECIMAL(18, 2),
    DasDurationStart NVARCHAR(255),
    DasDurationEnd NVARCHAR(255),
    DasDurationStartDate DATETIMEOFFSET,
    DasDurationEndDate DATETIMEOFFSET,
    SalesTarget DECIMAL(18, 2)
);

-- Step 2: Insert data into the temp table
INSERT INTO #ProjectDates
SELECT 
    P.DASId,
    P.DASCode,
    DP.ProjectId,
    (SELECT Name FROM vEmployeeAll WHERE EmpId = P.CreatedBy) AS CreatedBy,
    P.UserRole AS CreatedByRole,
    (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId) AS Team,
    (SELECT Region FROM SS_Region WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS Region,
    (SELECT DistrictName FROM tblDistrictMasterNew WHERE DistrictId IN (SELECT DistrictId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS District,
    (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) AS Territory,
    DP.CustomerName AS Doctor,
    DP.CustomerSpeciality AS Speciality,
    P.Honorarium,
    (((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium) AS HonorariumRatio,
    FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMM-yyyy') AS DasDurationStart,
    FORMAT(DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')), 'MMM-yyyy') AS DasDurationEnd,
    TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
    DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate,
    (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) AS SalesTarget
FROM 
    DAS_DD_DASProject AS P 
LEFT JOIN 
    DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId;

-- Step 3: Create another temp table to store sales data within the date range
CREATE TABLE #SalesAchieved (
    DASId INT,
    TotalSalesAchieved DECIMAL(18, 2)
);

-- Step 4: Insert sales data into the temp table
-- Step 4: Insert sales data into the temp table
WITH ProjectDates AS (
    SELECT DASId, ProjectId, MIN(CAST(DasDurationStartDate AS date)) AS MinStartDate, MAX(CAST(DasDurationEndDate AS date)) AS MaxEndDate
    FROM #ProjectDates
    GROUP BY DASId, ProjectId
),
SalesCTE AS (
    SELECT [3S ProductID], Rate, InvoiceDate
    FROM SS_Vw_Sales
    WHERE InvoiceDate >= (SELECT MIN(MinStartDate) FROM ProjectDates)
        AND (InvoiceDate <= (SELECT MAX(MaxEndDate) FROM ProjectDates) OR InvoiceDate <= GETDATE())
),
ProjectProductCTE AS (
    SELECT PD.DASId, DP.ProductId
    FROM ProjectDates PD
    JOIN DAS_DD_ProjProduct DP ON PD.ProjectId = DP.ProjectId
)
INSERT INTO #SalesAchieved (DASId, TotalSalesAchieved)
SELECT PPC.DASId, ISNULL(SUM(S.Rate), 0) AS TotalSalesAchieved
FROM ProjectProductCTE PPC
JOIN SalesCTE S ON S.[3S ProductID] = PPC.ProductId
    AND S.InvoiceDate BETWEEN (SELECT MIN(MinStartDate) FROM ProjectDates) AND (SELECT MAX(MaxEndDate) FROM ProjectDates)
GROUP BY PPC.DASId;

-- Step 5: Determine DASProgress and DASOutcome using the input deviation threshold
SELECT TOP 5
    PD.DASId,
    PD.DASCode,
    PD.ProjectId,
    PD.CreatedBy,
    PD.CreatedByRole,
    PD.Team,
    PD.Region,
    PD.District,
    PD.Territory,
    PD.Doctor,
    PD.Speciality,
    PD.Honorarium,
    PD.HonorariumRatio,
    PD.DasDurationStart,
    PD.DasDurationEnd,
    PD.SalesTarget,
    ISNULL(SA.TotalSalesAchieved, 0) AS SalesAchieved,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) < 0 THEN 0
        ELSE DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())
    END AS DurationPassedMonths,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                ELSE CAST((DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
            END
    END AS DurationPassedPercentage,
    CASE 
        WHEN DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) < 0 THEN 0
        ELSE DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate)
    END AS TimeLeftMonths,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                ELSE CAST((DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
            END
    END AS TimeLeftPercentage,
    CASE 
        WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
        ELSE 'off-track'
    END AS DASProgress,
    CASE 
        WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
        ELSE 'unsuccessful'
    END AS DASOutcome,
	'in-progress' AS DASCompletionStatus
FROM 
    #ProjectDates PD
LEFT JOIN 
    #SalesAchieved SA ON PD.DASId = SA.DASId
WHERE 
    GETDATE() < PD.DasDurationEndDate -- Only consider in-progress DAS
    AND ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold -- Ensure DAS is on-track
ORDER BY 
    SA.TotalSalesAchieved DESC; -- Order by TotalSalesAchieved to get top successful running DAS
-- Clean up temp tables
DROP TABLE #ProjectDates;
DROP TABLE #SalesAchieved;

END
GO
