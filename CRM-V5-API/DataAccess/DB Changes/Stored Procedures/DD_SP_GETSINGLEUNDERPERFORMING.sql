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

		CREATE TABLE #DASAssocitedProductSales (
			ProjectId INT,
			SalesAchieved DECIMAL(18, 2)
		);

		WITH ProjectCTE AS (SELECT pr.ProjectId, pr.TeamId, t.Name AS TeamName, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality,		
			pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, cm.Id, cm.Comment, cm.AddedBy,
			emp1.Name AS Name, cm.AddedOn, cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment, 
			rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedByName , pr.CreatedOn , das.NoofMonths	,
				ROW_NUMBER() OVER (PARTITION BY pr.ProjectId ORDER BY pr.ProjectId) AS RowCounts
	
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
	
		)

		SELECT *
		INTO #ProjectCTE
		FROM ProjectCTE;


		-- Insert sales data into the temporary table
		INSERT INTO #DASAssocitedProductSales
		SELECT DISTINCT p.ProjectId, SUM(S.Rate) AS SalesAchieved
		FROM SS_Vw_Sales S
		Left JOIN #ProjectCTE p ON S.[3S ProductID] = p.ProductId
		WHERE S.InvoiceDate BETWEEN p.CreatedOn AND DATEADD(MONTH, p.NoofMonths, p.CreatedOn) And p.RowCounts = 1
		GROUP BY p.ProjectId


		SELECT p.*,
			 ISNULL(sales.SalesAchieved, 0.00) AS SalesAchieved
		FROM #ProjectCTE p
		LEFT JOIN #DASAssocitedProductSales  sales ON sales.ProjectId = p.ProjectId
		ORDER BY p.AddedOn DESC, p.ReplyAddedOn DESC;


		Drop Table #DASAssocitedProductSales
		Drop Table #ProjectCTE

    --Commented Shoaib Code by Areeb 16082024
	--SELECT pr.ProjectId, pr.TeamId, t.Name AS TeamName, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality,		
	--pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, cm.Id, cm.Comment, cm.AddedBy,
	--emp1.Name AS Name, cm.AddedOn, cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment, 
	--rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedBy	
	--FROM DAS_DD_Project pr
	--LEFT JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
	--LEFT JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
	--LEFT JOIN SS_TEAM t ON pr.TeamId = t.TeamId
	--LEFT JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
	--LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
	--LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
	--LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
	--LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
	--WHERE pr.ProjectId IN (
	--	SELECT pr.ProjectId
	--	FROM DAS_DD_Project pr
	--	LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
	--	WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
	--	GROUP BY pr.ProjectId
	--	HAVING COUNT(team.FK_TeamId) = 1
	--)
	--ORDER BY cm.AddedOn DESC,
	--rcm.AddedOn DESC

END
GO

