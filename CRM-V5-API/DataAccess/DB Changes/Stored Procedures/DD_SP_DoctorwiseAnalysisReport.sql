IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport
END
GO

CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport 
	@DoctorCode INT,
    @DASCompletionStatus INT, --1 = Running , 2 = completed
    @DeviationThreshold INT,
    @HonorariumAmount NVARCHAR(MAX) = NULL,
	@Amount INT = NULL,
	@TrackingStartDate DATETIME = NULL,
	@TrackingEndDate DATETIME = NULL,
	@TeamId INT = NULL,
	@Region NVARCHAR(MAX) = NULL,
	@District NVARCHAR(MAX) = NULL,
	@TerritoryId NVARCHAR(MAX) = NULL,
	@ProductIds NVARCHAR(MAX) = NULL
AS
BEGIN

CREATE TABLE #DoctorwiseResults (
    DASId INT,
    ProjectId INT,
    TeamId INT,
    TeamName NVARCHAR(MAX),
    CustomerCode INT,
    CustomerName NVARCHAR(MAX),
    CustomerSpeciality NVARCHAR(MAX),
    CustomerClass NVARCHAR(MAX),
    CustomerEnlistedDate DATETIME,
    TerritoryId INT,
    Territory NVARCHAR(MAX),
    CityId INT,
    City NVARCHAR(MAX),
    RegionId INT,
    Region NVARCHAR(MAX),
    DistrictId INT,
    District NVARCHAR(MAX),
    PlannedBusiness DECIMAL(18, 2),
    Honorarium DECIMAL(18, 2),
    HonorariumRatio DECIMAL(18, 2),
    CreatedOn DATETIME,
    DasDurationStartDate DATETIMEOFFSET,
    DasDurationEndDate DATETIMEOFFSET
);

Insert into #DoctorwiseResults
SELECT 
        P.DASId,
        P.ProjectId,
        DP.TeamId, 
        (select Name from SS_Team Where TeamId = DP.TeamId) as TeamName,
        P.CustomerCode,
        P.CustomerName,
		P.CustomerSpeciality,
        (Select Name From DAS_Classification Where CId IN(Select Cid from DAS_Doctor Where DoctorId = P.CustomerCode) )as CustomerClass,
		(Select EnlistedDate from DAS_Doctor Where DoctorId = P.CustomerCode) as CustomerEnlistedDate,
        P.TerritoryId,
	    (select TerritoryName from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) as Territory,
	    (Select CityID from SS_City Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId)) as CityId,
	    (Select City from SS_City Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId)) as City,
	    (select RegionId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) as RegionId,
	    (select RegionName from tblRegionMasterNew Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId)) as Region,
	    (select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) as DistrictId,
	    (select DistrictName from tblDistrictMasterNew Where DistrictId IN (select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId)) as District,
        ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) AS PlannedBusiness,
        P.Honorarium,
        (((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) / P.Honorarium) AS HonorariumRatio,
		P.CreatedOn,
        TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
        DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    WHERE 
        P.CustomerCode = @DoctorCode
        AND 
        (
            (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --running
            OR 
            (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --completed
        )
        AND(
			@HonorariumAmount IS NULL 
			OR (
				@HonorariumAmount = 'Greater Than' AND P.Honorarium > @Amount
				OR @HonorariumAmount = 'Less Than' AND P.Honorarium < @Amount
				)
			)
        AND (@TrackingStartDate IS NULL OR P.CreatedOn >= @TrackingStartDate)
        AND (@TrackingEndDate IS NULL OR P.CreatedOn <= @TrackingEndDate)
        AND (@TeamId IS NULL OR DP.TeamId = @TeamId)
        AND (@Region IS NULL OR (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) = @Region)
        AND (@District IS NULL OR (SELECT DistrictId FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) = @District)
        AND (@TerritoryId IS NULL OR P.TerritoryId = @TerritoryId)
        AND (
            @ProductIds IS NULL 
            OR DP.ProjectId IN (SELECT ProjectId FROM DAS_DD_ProjProduct WHERE ProductId IN (@ProductIds))
        );
    GROUP BY 
        DP.TeamId,P.TerritoryId,P.DASId, P.MonthlyInstallments, P.Honorarium, DP.TrackingRequest, P.NoofMonths, P.ProjectId, P.CreatedOn,P.CustomerCode,P.CustomerName,P.CustomerSpeciality

-- Create temporary table for product associations
CREATE TABLE #DoctorAssocitedDASProduct (
    ProjectId INT,
    ProductId NVARCHAR(50)
);

-- Insert product IDs associated with each project into the temporary table
INSERT INTO #DoctorAssocitedDASProduct
SELECT DP.ProjectId, PP.ProductId
FROM #DoctorwiseResults DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
Group By DP.ProjectId, PP.ProductId;

-- Create temporary table for product sales
CREATE TABLE #DoctorAssocitedDASProductSales (
    ProjectId INT,
    Sales DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #DoctorAssocitedDASProductSales
SELECT DP.ProjectId, SUM(S.Rate) AS Sales
FROM SS_Vw_Sales S
INNER JOIN #DoctorAssocitedDASProduct DP ON S.[3S ProductID] = DP.ProductId
INNER JOIN #DoctorwiseResults DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

-- Step 4: Select results with additional calculations
SELECT 
    P.*,
    SA.Sales,
    CASE 
        WHEN ABS(ISNULL(SA.Sales, 0) - DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
        ELSE 'off-track'
    END AS DASProgress,
    CASE 
        WHEN ABS(ISNULL(SA.Sales, 0) - DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
        ELSE 'unsuccessful'
    END AS DASOutcome,
    CASE
        WHEN GETDATE() >= P.DasDurationEndDate THEN 'completed'
        ELSE 'in-progress'
    END AS DASCompletionStatus,
	CASE
        WHEN P.PlannedBusiness > 0 THEN 
            CASE
                WHEN (SA.Sales / P.PlannedBusiness) * 100 > 100 THEN 100
                ELSE (SA.Sales / P.PlannedBusiness) * 100
            END
        ELSE 0
    END AS targetAchievementPercentage,
     CASE 
    WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = P.ProjectId) = 0 THEN CAST(0 AS BIT)
    ELSE CAST(1 AS BIT)
	END AS IsSingleTeam
FROM #DoctorwiseResults P
LEFT JOIN #DoctorAssocitedDASProductSales SA ON P.ProjectId = SA.ProjectId;

-- Step 5: Drop the temporary table once done
DROP TABLE #DoctorAssocitedDASProduct;
DROP TABLE #DoctorAssocitedDASProductSales;
DROP TABLE #DoctorwiseResults;

END
GO
