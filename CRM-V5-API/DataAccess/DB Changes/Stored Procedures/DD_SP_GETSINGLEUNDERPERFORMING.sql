IF OBJECT_ID('dbo.DD_SP_GETSINGLEUNDERPERFORMING', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETSINGLEUNDERPERFORMING
END
GO

--added by : Muhammad Shoaib On 20 May 2024
CREATE PROCEDURE DD_SP_GETSINGLEUNDERPERFORMING
AS
BEGIN
	SELECT DISTINCT
		pr.ProjectId,    pr.TeamId,    t.Name AS TeamName,    pr.TerritoryId,    ter.TerritoryName,    pr.SPO_Name,    pr.CustomerCode,    pr.CustomerName,
		pr.CustomerSpeciality,    pr.CustomerCity,    pro.ProductId,    pro.Units,    pro.Value,    das.Honorarium,    das.AcademicSpeciality,    pr.RequestCreatedOn ,
		cm.Id, cm.Comment, emp.Name, cm.AddedOn, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment , rcm.AddedOn AS ReplyAddedOn, emp.Name AS ReplyAddedBy
	
	FROM    DAS_DD_Project pr
		INNER JOIN     DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
		INNER JOIN     DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
		INNER JOIN     SS_TEAM t ON pr.TeamId = t.TeamId
		INNER JOIN     tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
		LEFT JOIN	   DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
		LEFT JOIN      DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID 
		LEFT JOIN	   vEmployeeAll emp ON cm.AddedBy = emp.EmpId AND rcm.AddedBy = emp.EmpId
	WHERE
		pr.ProjectId IN (
			SELECT pr.ProjectId
			FROM DAS_DD_Project pr
			INNER JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId 
			WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
			GROUP BY pr.ProjectId
			HAVING COUNT(team.Fk_TeamId)  = 1
		);
END
GO

