IF OBJECT_ID('dbo.DD_SP_GetApprovedProjects_For_SM', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetApprovedProjects_For_SM
END
GO

CREATE PROCEDURE DD_SP_GetOpenDASDetails
@EmpId INT 
AS 
BEGIN
	
		SELECT pro.ProjectId, das.DASId, reg.RegionName, dist.DistrictName, ter.TerritoryName, das.CustomerName, das.CustomerSpeciality, das.Honorarium, das.CreatedOn,pro.ProjectDuration ,
		(SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = pro.ProjectId) AS SalesTarget,
		(SELECT SUM(sales.Rate) 
		 FROM Ss_vw_sales sales 
		 JOIN DAS_DD_ProjProduct prod ON sales.[3S ProductID] = prod.ProductId
		 WHERE prod.ProjectId = pro.ProjectId) AS SalesAchieved,
		DATEDIFF(DAY, das.CreatedOn, GETDATE()) AS DurationPassedDays,
		(pro.ProjectDuration - DATEDIFF(DAY, das.CreatedOn, GETDATE())) AS DurationRemainingDays
		FROM DAS_DD_Project pro
		JOIN DAS_DD_DASProject das ON pro.ProjectId = das.ProjectId
		JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
		JOIN tblDistrictMasterNew dist ON das.TeamId = dist.TeamId 
		JOIN tblregionmasternew reg ON dist.RegionId = reg.RegionID

		WHERE pro.ProjectStatusId IN(1,2,4,5,6,7) AND pro.CreatedBy = @EmpId

END
GO