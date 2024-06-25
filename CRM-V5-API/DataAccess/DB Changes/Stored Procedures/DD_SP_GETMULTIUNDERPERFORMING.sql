IF OBJECT_ID('dbo.DD_SP_GETMULTIUNDERPERFORMING', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETMULTIUNDERPERFORMING
END
GO


CREATE PROCEDURE DD_SP_GETMULTIUNDERPERFORMING
AS
BEGIN			
		WITH ProjectDetails AS (
			SELECT 
				p.ProjectId, p.TeamId, t.Name as TeamName, p.TerritoryId, ter.TerritoryName, p.SPO_Name, p.CustomerCode, p.CustomerName,
				p.CustomerSpeciality, p.CustomerCity, pro.ProductId, pro.Units, pro.Value,das.Honorarium, das.AcademicSpeciality, cm.Id, cm.Comment, cm.AddedBy, emp1.Name, 
				cm.AddedOn, cm.Attachment,rcm.Id as ReplyCommentId, rcm.Comment as ReplyComment, rcm.AddedBy as ReplyCommentEmpId, rcm.AddedOn as ReplyAddedOn, 
				emp2.Name as ReplyAddedByName, ROW_NUMBER() OVER (PARTITION BY p.ProjectId ORDER BY p.ProjectId) AS rn
				,(SELECT SUM(sales.Rate) 
				 FROM Ss_vw_sales sales 
				 JOIN DAS_DD_ProjProduct prod ON sales.[3S ProductID] = prod.ProductId
				 WHERE prod.ProjectId = pro.ProjectId) AS SalesAchieved
				FROM 
					DAS_DD_Project p
				LEFT JOIN DAS_DD_ProjProduct pro ON p.ProjectId = pro.ProjectId
				LEFT JOIN DAS_DD_DASProject das ON p.ProjectId = das.ProjectId
				LEFT JOIN SS_TEAM t ON p.TeamId = t.TeamId
				LEFT JOIN tblTerritoryMasterNew ter ON p.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pro.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
				LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
				LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
				WHERE 
					p.ProjectId IN (
						SELECT pt.FK_DAS_DD_ProjectId
						FROM DAS_DD_ProjTeams pt
						INNER JOIN DAS_DD_Project p ON p.ProjectId = pt.FK_DAS_DD_ProjectId
						WHERE p.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
						GROUP BY pt.FK_DAS_DD_ProjectId
						HAVING COUNT(pt.Fk_TeamId) > 1
					)
			)
			SELECT 
				ProjectId, TeamId, TeamName, TerritoryId, TerritoryName, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, CustomerCity,ProductId, Units, Value,
				Honorarium, AcademicSpeciality, Id, Comment, AddedBy, Name, AddedOn, Attachment, ReplyCommentId, ReplyComment, ReplyCommentEmpId, ReplyAddedOn, ReplyAddedByName,SalesAchieved
			FROM ProjectDetails			
			ORDER BY ProjectId;
END
GO