IF OBJECT_ID('dbo.DD_SP_GETMULTIUNDERPERFORMING', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETMULTIUNDERPERFORMING
END
GO


CREATE PROCEDURE DD_SP_GETMULTIUNDERPERFORMING
AS
BEGIN			
	SELECT 
    pr.ProjectId, STRING_AGG(CAST(team.FK_TeamId AS NVARCHAR(MAX)), ', ') AS TeamIds, STRING_AGG(t.Name, ', ') AS TeamNames, pr.TerritoryId, 
    ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, pr.CustomerCity, pro.ProductId, pro.Units,  pro.Value, 
    das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, cm.Id, cm.Comment, cm.AddedBy, emp1.Name AS Name, cm.AddedOn, 
    cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment, rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedByName    
	
	FROM 
    DAS_DD_Project pr
	
	LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
	LEFT JOIN SS_TEAM t ON team.FK_TeamId = t.TeamId
	LEFT JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
	LEFT JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
	LEFT JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
	LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
	LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
	LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
	LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
	WHERE 
		pr.ProjectId IN (
		SELECT pr.ProjectId FROM DAS_DD_Project pr
			LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
			WHERE	pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
			GROUP BY pr.ProjectId
			HAVING COUNT(team.FK_TeamId) > 1
		)
	GROUP BY 
		pr.ProjectId, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, 
		pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, 
		cm.Id, cm.Comment, cm.AddedBy, emp1.Name, cm.AddedOn, cm.Attachment, rcm.Id, rcm.Comment, rcm.AddedBy, rcm.AddedOn, emp2.Name
	ORDER BY 
		cm.AddedOn DESC, 
		rcm.AddedOn DESC;


END
GO