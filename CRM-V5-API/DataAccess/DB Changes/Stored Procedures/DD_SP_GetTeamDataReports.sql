IF OBJECT_ID('dbo.DD_SP_GetTeamDataReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamDataReports
END
GO
CREATE PROCEDURE DD_SP_GetTeamDataReports
 @ProjectId INT
AS

SELECT 
    T.TeamId as TeamId, T.Name as TeamName, R.RegionName, D.DistrictName, TM.TerritoryName, E.Name
FROM DAS_DD_ProjTeams as PT
INNER JOIN DAS_DD_Project as P On P.ProjectId = PT.FK_DAS_DD_ProjectId
INNER JOIN SS_Team as T On T.TeamId = PT.FK_TeamId
INNER JOIN tblTerritoryMasterNew as TM On TM.TerritoryId = P.TerritoryId
INNER JOIN tblDistrictMasterNew as D On D.DistrictId = TM.DistrictId
INNER JOIN tblregionmasternew as R On R.TeamId = P.TeamId AND R.RegionID = D.RegionId
LEFT JOIN vEmployeeAll as E On E.EmpId = PT.EmployeeId
WHERE FK_DAS_DD_ProjectId = @ProjectId 
GROUP BY T.TeamId, T.Name, D.DistrictName, TM.TerritoryName, E.Name, R.RegionName

UNION ALL

SELECT P.TeamId as TeamId, T.Name as TeamName, R.RegionName, D.DistrictName, TM.TerritoryName,
    (Select TOP(1) Name from vEmployeeAll Where EmpId IN (SELECT EmpId From tblEmpTeamsNew Where TeamId IN(P.TeamId))
	and DsgCode = '000130' Order By DateJoin DESC) as Name
FROM DAS_DD_Project as P
INNER JOIN SS_Team as T On T.TeamId = P.TeamId
INNER JOIN tblTerritoryMasterNew as TM On TM.TerritoryId = P.TerritoryId
INNER JOIN tblDistrictMasterNew as D On D.DistrictId = TM.DistrictId
INNER JOIN tblregionmasternew as R On R.TeamId = P.TeamId AND R.RegionID = D.RegionId
WHERE P.ProjectId = @ProjectId
GROUP BY P.TeamId, T.Name,R.RegionName,D.DistrictName,TM.TerritoryName
END