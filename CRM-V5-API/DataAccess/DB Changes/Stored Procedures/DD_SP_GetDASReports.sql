IF OBJECT_ID('dbo.DD_SP_GetDASReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASReports
END
GO
CREATE PROCEDURE DD_SP_GetDASReports
  @DeviationThreshold INT
AS
BEGIN

WITH DateParsed AS (
    SELECT 
    P.DASId,
    P.DASCode,
    P.ProjectId,
	DP.TeamId, 
    (select Name from SS_Team Where TeamId = DP.TeamId) as Team,
    DP.CustomerCode,
    DP.CustomerName,
    (SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
     DP.TerritoryId,
	(select TerritoryName from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) as Territory,
	(Select CityID from SS_City Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as CityId,
	(Select City from SS_City Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as City,
	(select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) as RegionId,
	(select RegionName from tblRegionMasterNew Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as Region,
	(select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) as DistrictId,
	(select DistrictName from tblDistrictMasterNew Where DistrictId IN (select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)) as District,
    (SELECT TOP 1 DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Code = P.DASId AND Status = 3 AND FormId = 2) AS DasApprovedDate,
    CAST(DP.TrackingRequest AS DATETIME) AS TrackingStartedFrom,
    P.MonthlyInstallments as DasDuration,
	P.Honorarium,
	 CASE 
        WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = P.ProjectId) = 0 THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
    END AS IsSingleTeam,
	TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
	DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
 FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    WHERE P.DASId IN (SELECT Code FROM DAS_DD_TransactionLogTAB WHERE Status = 3 AND FormId = 2)
)
SELECT *,
	 STUFF((
           SELECT ', ' + SP.Name 
           FROM DAS_DD_ProjTeams AS T
           INNER JOIN SS_Team AS SP ON T.FK_TeamId = SP.TeamId
           WHERE T.FK_DAS_DD_ProjectId = P.ProjectId
           FOR XML PATH(''), TYPE
       ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS SharedTeams
INTO #ProcessedData
FROM DateParsed as P
GROUP BY 
    DASId,DASCode,TeamId, Team, CustomerCode, CustomerName, CreatedBy, TerritoryId, Territory,CityId, City , RegionId, Region,DistrictId, District, DasApprovedDate,
    TrackingStartedFrom, DasDuration, Honorarium, IsSingleTeam,P.ProjectId, DasDurationEndDate, DasDurationStartDate

-- Create temporary table for product associations
CREATE TABLE #DASProductAccociation (
    ProjectId INT,
    ProductId NVARCHAR(50)
);
INSERT INTO #DASProductAccociation
SELECT DP.ProjectId, PP.ProductId
FROM #ProcessedData DP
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
INNER JOIN #ProcessedData DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

Select * ,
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
END AS DASCompletionStatus
From #ProcessedData PD 
LEFT JOIN #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId;


DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;
Drop Table #ProcessedData
END
GO