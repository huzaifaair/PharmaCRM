IF OBJECT_ID('dbo.DD_SP_GetOpenDASByTeam', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetOpenDASByTeam
END
GO

CREATE PROCEDURE DD_SP_GetOpenDASByTeam
@TeamId INT 
AS 
BEGIN			
	SELECT pro.ProjectId,pro.ProjectName, das.DASCode,das.DASId,  
	(select RegionId from tblTerritoryMasterNew WHERE TerritoryId = pro.TerritoryId) as RegionId,
	(select RegionName from tblregionmasternew Where RegionId IN( select RegionId from tblTerritoryMasterNew WHERE TerritoryId = pro.TerritoryId)) as Region,
	(select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = pro.TerritoryId) as DistrictId,
	(select DistrictName from tblDistrictMasterNew Where DistrictId IN (select DistrictId from tblTerritoryMasterNew WHERE TerritoryId = pro.TerritoryId)) as District
	,ter.TerritoryName, das.CustomerName, das.CustomerSpeciality, das.Honorarium, ISNULL(das.CreatedOn,pro.CreatedOn) as CreatedOn,pro.ProjectDuration,das.TeamId,
	DATEDIFF(DAY, das.CreatedOn, GETDATE()) AS DurationPassedDays,
	(pro.ProjectDuration - DATEDIFF(DAY, das.CreatedOn, GETDATE())) AS DurationRemainingDays,
	(SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = pro.ProjectId) AS SalesTarget
	--(SELECT SUM(sales.Rate) FROM Ss_vw_sales sales 		 JOIN DAS_DD_ProjProduct prod ON sales.[3S ProductID] = prod.ProductId
	--		WHERE prod.ProjectId = pro.ProjectId) AS SalesAchieved
	
	FROM DAS_DD_DASProject das
	
	INNER JOIN DAS_DD_Project pro ON das.ProjectId = pro.ProjectId
	INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
	WHERE pro.ProjectStatusId IN(1,2,4,5,6,7) AND pro.TeamId = @TeamId
END
GO