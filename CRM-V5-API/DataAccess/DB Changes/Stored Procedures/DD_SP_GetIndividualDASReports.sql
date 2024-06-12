IF OBJECT_ID('dbo.DD_SP_GetIndividualDASReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetIndividualDASReports
END
GO
CREATE PROCEDURE DD_SP_GetIndividualDASReports
AS
BEGIN
WITH DateParsed AS (
    SELECT 
    P.DASId,
    P.ProjectId,
    P.IsDASClosed AS IsDasClosed,
    (select Name from SS_Team Where TeamId = DP.TeamId) as Team,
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
        WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = P.ProjectId) = 1 THEN CAST(1 AS BIT)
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
    WHERE P.DASId IN (SELECT Code FROM DAS_DD_TransactionLogTAB WHERE Status = 3 AND FormId = 2)
)
SELECT *,
    DATEDIFF(MONTH, TrackingRequestDate, GETDATE()) AS MonthsPassed,
    CASE 
        WHEN P.DasDuration > 0 THEN 
            ROUND(DATEDIFF(MONTH, TrackingRequestDate, GETDATE()) * 100.0 / P.DasDuration, 2)
        ELSE 
            NULL 
    END AS DurationPassedPercentage
FROM DateParsed as P
GROUP BY 
    DASId, IsDasClosed, Team, CustomerName, CreatedBy, SPO, Territory, City, Region, District, DasApprovedDate,
    TrackingStartedFrom, DasDuration, Honorarium, IsSingleTeam, PlannedBusiness, HonorariumRatio, TrackingRequestDate,P.ProjectId

END
GO