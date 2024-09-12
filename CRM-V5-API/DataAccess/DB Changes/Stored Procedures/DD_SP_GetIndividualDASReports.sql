IF OBJECT_ID('dbo.DD_SP_GetIndividualDASReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetIndividualDASReports
END
GO
CREATE PROCEDURE DD_SP_GetIndividualDASReports
	@DASId INT
AS
BEGIN
WITH DateParsed AS (
    SELECT 
    P.DASId,
    P.DASCode,
    P.ProjectId,
    P.IsDASClosed AS IsDasClosed,
    (select Name from SS_Team Where TeamId = DP.TeamId) as Team,
    DP.TeamId as TeamId,
    DP.CustomerName,
    (SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
    (SELECT Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SPO' AND Code = P.DASId AND FormId = 2)) AS SPO,
	(select TerritoryName from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) as Territory,
	(Select City from SS_City Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as City,
	(select Region from SS_Region Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as Region,
	(select DistrictName from tblDistrictMasterNew Where DistrictId IN (select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as District,
    (SELECT TOP 1 DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Code = P.DASId AND Status = 3 AND FormId = 2) AS DasApprovedDate,
    DP.TrackingRequest AS TrackingStartedFrom,
    P.MonthlyInstallments as DasDuration,
	P.Honorarium,
	 CASE 
        WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = P.ProjectId) = 0 THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
    END AS IsSingleTeam,
	((Select SUM(Value) from DAS_DD_ProjProduct Where ProjectId = P.ProjectId) * P.MonthlyInstallments) as PlannedBusiness,
	(((Select SUM(Value) from DAS_DD_ProjProduct Where ProjectId = P.ProjectId) * P.MonthlyInstallments) /P.Honorarium ) as HonorariumRatio,
	CASE 
            WHEN CHARINDEX('-', DP.TrackingRequest) > 0 THEN 
                TRY_CAST(CONCAT(SUBSTRING(DP.TrackingRequest, 4, 4), '-', SUBSTRING(DP.TrackingRequest, 1, 2), '-01') AS DATE)
            ELSE
                TRY_CAST(CONCAT(SUBSTRING(DP.TrackingRequest, 1, 4), '-', SUBSTRING(DP.TrackingRequest, 6, LEN(DP.TrackingRequest)), '-01') AS DATE)
    END AS TrackingRequestDate
FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    WHERE P.DASId =@DASId 
	)

-- Insert results of CTE into a temporary table
SELECT *,
    DATEDIFF(MONTH, TrackingRequestDate, GETDATE()) AS MonthsPassed,
    CASE 
        WHEN P.DasDuration > 0 THEN 
            CAST(FLOOR(DATEDIFF(MONTH, TrackingRequestDate, GETDATE()) * 100.0 / P.DasDuration) AS DECIMAL(10, 0))
        ELSE 
            NULL
    END AS DurationPassedPercentage,
	TRY_PARSE(LEFT(P.TrackingStartedFrom, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
	DATEADD(MONTH, P.DasDuration, TRY_PARSE(LEFT(P.TrackingStartedFrom, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
    
INTO #DateParsed
FROM DateParsed AS P
GROUP BY 
    DASId, IsDasClosed, Team, CustomerName, CreatedBy, SPO, Territory, City, Region, District, DasApprovedDate,
	TrackingStartedFrom, DasDuration, Honorarium, IsSingleTeam, PlannedBusiness, HonorariumRatio, TrackingRequestDate, P.ProjectId, TeamId,DASCode;


-- Create temporary table for product associations
CREATE TABLE #DoctorAssocitedDASProduct (
    ProjectId INT,
    ProductId NVARCHAR(50)
);

-- Insert product IDs associated with each project into the temporary table
INSERT INTO #DoctorAssocitedDASProduct
SELECT DP.ProjectId, PP.ProductId
FROM #DateParsed DP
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
INNER JOIN #DateParsed DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

SELECT 
    P.*,
    SA.Sales,
	CASE
        WHEN P.PlannedBusiness > 0 THEN 
            CASE
                WHEN (SA.Sales / P.PlannedBusiness) * 100 > 100 THEN 100
                ELSE (SA.Sales / P.PlannedBusiness) * 100
            END
        ELSE 0
    END AS targetAchievementPercentage
FROM #DateParsed P
LEFT JOIN #DoctorAssocitedDASProductSales SA ON P.ProjectId = SA.ProjectId;

-- Step 5: Drop the temporary table once done
DROP TABLE #DateParsed;
DROP TABLE #DoctorAssocitedDASProduct;
DROP TABLE #DoctorAssocitedDASProductSales;
END
GO