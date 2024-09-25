SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDASReports
	@DeviationThreshold INT
    --@TrackingStartDate DATETIMEOFFSET = NULL,
    --@TrackingEndDate DATETIMEOFFSET = NULL,
    --@TeamId NVARCHAR(MAX) = NULL,
    --@Region NVARCHAR(255) = NULL,
    --@District NVARCHAR(255) = NULL,
    --@TerritoryId NVARCHAR(255) = NULL,
    --@ProductIds NVARCHAR(MAX) = NULL,
    --@DASType NVARCHAR(255) = NULL,
    --@DASDuration NVARCHAR(255) = NULL,
    --@Doctor NVARCHAR(255) = NULL,
    --@HonorariumAmount NVARCHAR(255) = NULL,
    --@Amount DECIMAL(18, 2) = NULL
AS
BEGIN

-- Step 1: Create temporary table for project details
--CREATE TABLE #DASDetails (
--    DASId INT,
--    DASCode NVARCHAR(255),
--    ProjectId INT,
--    CreatedBy NVARCHAR(255),
--    CreatedByRole NVARCHAR(255),
--	CreatedOnMonth NVARCHAR(255),
--    CreatedOnMonthShortName NVARCHAR(255),
--	CreatedOnYear NVARCHAR(255),
--    Team NVARCHAR(255),
--    Region NVARCHAR(255),
--    District NVARCHAR(255),
--    Territory NVARCHAR(255),
--    Doctor NVARCHAR(255),
--    Speciality NVARCHAR(255),
--    Honorarium DECIMAL(18, 2),
--    HonorariumRatio DECIMAL(18, 2),
--    DasDurationStart NVARCHAR(255),
--    DasDurationEnd NVARCHAR(255),
--    DasDurationStartDate DATETIMEOFFSET,
--    DasDurationEndDate DATETIMEOFFSET,
--    SalesTarget DECIMAL(18, 2)
--);

---- Step 2: Insert data into the temp table
--DECLARE @SQL NVARCHAR(MAX);
--    SET @SQL = '
--    INSERT INTO #DASDetails
--    SELECT 
--        P.DASId,
--        P.DASCode,
--        DP.ProjectId,
--        (SELECT Name FROM vEmployeeAll WHERE EmpId = P.CreatedBy) AS CreatedBy,
--        P.UserRole AS CreatedByRole,
--		DATENAME(MONTH, P.CreatedOn) AS CreatedOnMonth,
--		FORMAT(CONVERT(DATETIME, P.CreatedOn, 100), ''MMM'') AS CreatedOnMonthShortName,
--		DATENAME(YEAR, P.CreatedOn) AS CreatedOnYear,
--        (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId) AS Team,
--        (SELECT RegionName FROM tblRegionMasterNew WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS Region,
--        (SELECT DistrictName FROM tblDistrictMasterNew WHERE DistrictId IN (SELECT DistrictId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) AS District,
--        (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) AS Territory,
--        DP.CustomerName AS Doctor,
--        DP.CustomerSpeciality AS Speciality,
--        P.Honorarium,
--        CASE 
--            WHEN P.Honorarium = 0 THEN 0
--            ELSE 
--                CASE
--                    WHEN ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium > 100 
--                        THEN 100
--                    ELSE ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium
--                END
--        END AS HonorariumRatio,
--        FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US''), ''MMM-yyyy'') AS DasDurationStart,
--        FORMAT(DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US'')), ''MMM-yyyy'') AS DasDurationEnd,
--        TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US'') AS DasDurationStartDate,
--        DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US'')) AS DasDurationEndDate,
--        (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) AS SalesTarget
--    FROM 
--        DAS_DD_DASProject AS P 
--    LEFT JOIN 
--        DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
--    WHERE 1=1 ';

--    IF @TrackingStartDate IS NOT NULL
--        SET @SQL = @SQL + ' AND TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US'') >= @TrackingStartDate';
--    IF @TrackingEndDate IS NOT NULL
--        SET @SQL = @SQL + ' AND TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US'') <= @TrackingEndDate';
--    IF @TeamId IS NOT NULL
--        SET @SQL = @SQL + ' AND DP.TeamId = @TeamId';
--    IF @Region IS NOT NULL
--        SET @SQL = @SQL + ' AND (SELECT RegionName FROM tblRegionMasterNew WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) = @Region';
--    IF @District IS NOT NULL
--        SET @SQL = @SQL + ' AND (SELECT DistrictName FROM tblDistrictMasterNew WHERE DistrictId IN (SELECT DistrictId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) = @District';
--    IF @TerritoryId IS NOT NULL
--        SET @SQL = @SQL + ' AND DP.TerritoryId = @TerritoryId';
--    IF @ProductIds IS NOT NULL
--        SET @SQL = @SQL + ' AND DP.ProjectId IN (SELECT ProjectId FROM DAS_DD_ProjProduct WHERE ProductId IN (' + @ProductIds + '))';
--    IF @DASType IS NOT NULL
--        SET @SQL = @SQL + ' AND P.DASType = @DASType';
--    IF @DASDuration IS NOT NULL
--        SET @SQL = @SQL + ' AND FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING ''en-US''), ''MMM-yyyy'') = @DASDuration';
--    IF @Doctor IS NOT NULL
--        SET @SQL = @SQL + ' AND DP.CustomerCode = @Doctor';
--    IF @HonorariumAmount IS NOT NULL
--	BEGIN
--		IF @HonorariumAmount = 'Greater Than'
--			SET @SQL = @SQL + ' AND P.Honorarium > @Amount';
--		ELSE IF @HonorariumAmount = 'Less Than'
--			SET @SQL = @SQL + ' AND P.Honorarium < @Amount';
--	END

--	EXEC sp_executesql @SQL,
--		N'@TrackingStartDate DATETIMEOFFSET, @TrackingEndDate DATETIMEOFFSET, @TeamId NVARCHAR(MAX), @Region NVARCHAR(255), @District NVARCHAR(255), @TerritoryId NVARCHAR(255), @ProductIds NVARCHAR(MAX), @DASType NVARCHAR(255), @DASDuration NVARCHAR(255), @Doctor NVARCHAR(255), @HonorariumAmount NVARCHAR(255), @Amount DECIMAL(18, 2)',
--		@TrackingStartDate, @TrackingEndDate, @TeamId, @Region, @District, @TerritoryId, @ProductIds, @DASType, @DASDuration, @Doctor, @HonorariumAmount, @Amount;

-- Create temporary table for product associations
CREATE TABLE #DASProductAccociation (
    ProjectId INT,
    ProductId NVARCHAR(50)
);
INSERT INTO #DASProductAccociation
SELECT DP.ProjectId, PP.ProductId
FROM #DASDetailReport DP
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
INNER JOIN #DASDetailReport DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

-- Step 5: Determine DASProgress and DASOutcome using the input deviation threshold
SELECT 
    PD.DASId,
    PD.DASCode,
    PD.ProjectId,
    PD.CreatedBy,
    PD.CreatedByRole,
	PD.CreatedOnMonth,
	PD.CreatedOnMonthShortName,
	PD.CreatedOnYear,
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
                WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) <= 0 THEN 0
                WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) <= 0 THEN 0
                ELSE 
                    CASE 
                        WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                        WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                        ELSE CAST((DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
                    END
            END
    END AS DurationPassedPercentage,
    CASE 
        WHEN DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) < 0 THEN 0
        ELSE DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate)
    END AS TimeLeftMonths,
     CASE   WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) <= 0 THEN 0
                WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) <= 0 THEN 0
                ELSE 
                    CASE 
                        WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                        WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                        ELSE CAST((DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
                    END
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
    #DASDetailReport PD
LEFT JOIN 
    #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId;

-- Clean up temp tables
--DROP TABLE #DASDetails;
DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;
END
GO
