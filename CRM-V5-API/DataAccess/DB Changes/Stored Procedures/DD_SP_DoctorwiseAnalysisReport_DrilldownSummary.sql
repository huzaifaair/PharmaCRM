IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport_DrilldownSummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport_DrilldownSummary
END
GO
CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport_DrilldownSummary 
	@DoctorCode INT,
    @DeviationThreshold INT
AS
BEGIN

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
    (SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
    P.UserRole AS CreatedByRole,
    (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId) AS Team,
    (SELECT Region FROM SS_Region WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS Region,
    (SELECT DistrictName FROM tblDistrictMasterNew WHERE DistrictId IN (SELECT DistrictId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS District,
    (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) AS Territory,
    DP.CustomerName AS Doctor,
    DP.CustomerSpeciality AS Speciality,
    P.Honorarium,
    CASE 
    WHEN ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium > 100 
        THEN 100
    ELSE ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium
    END AS HonorariumRatio,
    FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMM-yyyy') AS DasDurationStart,
    FORMAT(DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')), 'MMM-yyyy') AS DasDurationEnd,
    TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
    DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate,
    (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) AS SalesTarget
FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
Where P.CustomerCode = @DoctorCode;

-- Step 3: Create another temp table to store sales data within the date range
-- Create temporary table for product associations
CREATE TABLE #DoctorAssocitedDASProduct (
    ProjectId INT,
    ProductId NVARCHAR(50)
);

-- Insert product IDs associated with each project into the temporary table
INSERT INTO #DoctorAssocitedDASProduct
SELECT DP.ProjectId, PP.ProductId
FROM #ProjectDates DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
Group By DP.ProjectId, PP.ProductId;

-- Create temporary table for product sales
CREATE TABLE #DoctorAssocitedDASProductSales (
    ProjectId INT,
    TotalSalesAchieved DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #DoctorAssocitedDASProductSales
SELECT DP.ProjectId, SUM(S.Rate) AS TotalSalesAchieved
FROM SS_Vw_Sales S
INNER JOIN #DoctorAssocitedDASProduct DP ON S.[3S ProductID] = DP.ProductId
INNER JOIN #ProjectDates DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

-- Step 5: Determine DASProgress and DASOutcome using the input deviation threshold
SELECT 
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
    CASE
        WHEN GETDATE() >= PD.DasDurationEndDate THEN 'completed'
        ELSE 'in-progress'
    END AS DASCompletionStatus,
    CASE 
        WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = PD.ProjectId) = 0 THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
    END AS IsSingleTeam
FROM 
    #ProjectDates PD
LEFT JOIN #DoctorAssocitedDASProductSales SA ON PD.ProjectId = SA.ProjectId;

-- Clean up temp tables
DROP TABLE #ProjectDates;
DROP TABLE #DoctorAssocitedDASProductSales;
DROP TABLE #DoctorAssocitedDASProduct;

END
GO
