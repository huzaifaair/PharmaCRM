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
	SELECT pr.ProjectId, pr.TeamId, t.Name AS TeamName, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality,		
	pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, cm.Id, cm.Comment, cm.AddedBy,
	emp1.Name AS Name, cm.AddedOn, cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment, 
	rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedBy	
	FROM DAS_DD_Project pr
	LEFT JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
	LEFT JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
	LEFT JOIN SS_TEAM t ON pr.TeamId = t.TeamId
	LEFT JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
	LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
	LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
	LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
	LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
	WHERE pr.ProjectId IN (
		SELECT pr.ProjectId
		FROM DAS_DD_Project pr
		LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
		WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
		GROUP BY pr.ProjectId
		HAVING COUNT(team.FK_TeamId) = 1
	)
	ORDER BY cm.AddedOn DESC,
	rcm.AddedOn DESC

END
GO

