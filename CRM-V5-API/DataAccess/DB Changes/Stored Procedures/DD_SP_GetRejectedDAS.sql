IF OBJECT_ID('dbo.DD_SP_GetRejectedDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRejectedDAS
END
GO

CREATE PROCEDURE DD_SP_GetRejectedDAS
	@TeamId INT
AS
BEGIN
	SELECT d.DASId,d.DASCode,d.TitleofAccount,team.Name,ISNULL( pro.ProjectDuration,0) as ProjectDuration, * FROM DAS_DD_DASProject AS d                   
	LEFT JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
	LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
	LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId
	WHERE  d.ProjectStatusId IN (8, 9, 10, 11, 12, 13)
	AND d.TeamId = @TeamId
	AND d.CreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1) AND d.CreatedOn <= GETDATE()
	ORDER BY d.DASId DESC
END
