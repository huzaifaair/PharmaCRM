IF OBJECT_ID('dbo.DD_SP_GetTeamDataReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamDataReports
END
GO
CREATE PROCEDURE DD_SP_GetTeamDataReports
 @ProjectId INT
AS
BEGIN
 select T.Name as TeamName,R.RegionName,  D.DistrictName, TM.TerritoryName, E.Name  from DAS_DD_ProjTeams as PT
INNER JOIN DAS_DD_Project as P On P.ProjectId = PT.FK_DAS_DD_ProjectId
INNER JOIN SS_Team as T On T.TeamId = P.TeamId
INNER JOIN tblTerritoryMasterNew as TM On TM.TerritoryId = P.TerritoryId
INNER JOIN tblDistrictMasterNew as D On D.DistrictId = TM.DistrictId
INNER JOIN tblregionmasternew as R On R.TeamId = P.TeamId AND R.RegionID = D.RegionId
LEFT JOIN tblTerritorySPODetailNew as TE On TE.TerritoryID = P.TerritoryId
LEFT JOIN vEmployeeAll as E On E.EmpCode = TE.SPOEmpCode
Where FK_DAS_DD_ProjectId = @ProjectId 
Group by T.Name, D.DistrictName, TM.TerritoryName,E.Name,R.RegionName
END
GO