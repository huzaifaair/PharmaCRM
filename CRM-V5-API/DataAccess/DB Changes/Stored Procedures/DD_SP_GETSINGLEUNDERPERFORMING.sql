IF OBJECT_ID('dbo.DD_SP_GETSINGLEUNDERPERFORMING', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETSINGLEUNDERPERFORMING
END
GO

--added by : Muhammad Shoaib On 20 May 2024
CREATE PROCEDURE DD_SP_GETSINGLEUNDERPERFORMING
 @TeamId INT = NULL,
 @CreatedBy INT = NULL
AS
BEGIN

	DECLARE @DeviationPercentage INT = JSON_VALUE((Select Settings From DAS_DD_PoliciesDetailTAB Where PolicyId = 8), '$.DeviationPercentage');

		CREATE TABLE #DASAssocitedProductSales (
				ProjectId INT,
				SalesAchieved DECIMAL(18, 2),
				SalesTarget DECIMAL(18, 2)
			);

			CREATE TABLE #DASTargetSalesProduct (
				ProjectId INT,
				SalesTarget DECIMAL(18, 2)
			);

			CREATE TABLE #DASProjectDurationPercentage (
				ProjectId INT,
				DurationPercentage DECIMAL(18, 2),
				SalesTargetPercentage DECIMAL(18, 2)
			);

			WITH ProjectCTE AS ( SELECT 
				pr.ProjectId, 
				pr.ProjectName, 
				das.DASId,
				pr.TeamId,
					ISNULL(pr.TeamName, (Select Name as TeamName FROM SS_Team Where TeamID = pr.TeamID)) AS TeamName,
					pr.TerritoryId, 
					ter.TerritoryName, 
					pr.SPO_Name, 
					pr.CustomerCode, 
					pr.CustomerName, 
					pr.CustomerSpeciality, 
					pr.CustomerCity, 
					pro.ProductId, 
					pro.Units,  
					pro.Value, 
					das.Honorarium, 
					das.AcademicSpeciality, 
					pr.RequestCreatedOn, 
					cm.Id, 
					cm.Comment, 
					cm.AddedBy, 
					emp1.Name AS Name, 
					cm.AddedOn, 
					cm.Attachment, 
					rcm.Id AS ReplyId, 
					rcm.Comment AS ReplyComment, 
					rcm.AddedBy AS ReplyAddedby, 
					rcm.AddedOn AS ReplyAddedOn, 
					emp2.Name AS ReplyAddedByName, 
					das.NoofMonths , 
					pr.TrackingRequest,
					CAST(TRY_PARSE(LEFT(TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') as datetime) as FromDate,
					CAST(DATEADD(MONTH, NoofMonths, TRY_PARSE(LEFT(TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))as datetime) as ToDate,
					ROW_NUMBER() OVER (PARTITION BY pr.ProjectId ORDER BY pr.ProjectId) AS RowCounts 
				FROM DAS_DD_Project pr
				LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
				LEFT JOIN SS_TEAM t ON team.FK_TeamId = t.TeamId
				JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
				JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
				LEFT JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
				LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
				LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
				WHERE 
					pr.ProjectId IN (
						SELECT pr.ProjectId 
						FROM DAS_DD_Project pr
						LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
						WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND 
						( (@TeamId IS NULL OR pr.TeamId = @TeamId) AND (@CreatedBy IS NULL OR pr.CreatedBy = @CreatedBy) )
						GROUP BY pr.ProjectId
						HAVING COUNT(team.FK_TeamId) = 0
					)
					AND pro.ProductId <> '' AND pro.Value <> 0 AND das.Honorarium != 0
					AND ( (@TeamId IS NULL OR pr.TeamId = @TeamId) AND (@CreatedBy IS NULL OR pr.CreatedBy = @CreatedBy) )
				GROUP BY 
					pr.ProjectId,pr.ProjectName,das.DASId, pr.TeamId, pr.TeamName,   pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, 
					pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, 
					cm.Id, cm.Comment, cm.AddedBy, emp1.Name, cm.AddedOn, cm.Attachment, rcm.Id, rcm.Comment, rcm.AddedBy, rcm.AddedOn, emp2.Name , das.NoofMonths , 
					pr.TrackingRequest  
		)

		SELECT *
		INTO #ProjectCTE
		FROM ProjectCTE;

		INSERT INTO #DASTargetSalesProduct
		Select ProjectId ,SUM(Value) From DAS_DD_ProjProduct
		Where ProjectId IN (Select distinct(ProjectId) from #ProjectCTE) AND Value > 0
		GROUP By ProjectId 


		-- Insert sales data into the temporary table
		INSERT INTO #DASAssocitedProductSales
		SELECT DISTINCT p.ProjectId, SUM(S.Rate) AS SalesAchieved , sales.SalesTarget FROM SS_Vw_Sales S
		JOIN #ProjectCTE p ON S.[3S ProductID] = p.ProductId
		JOIN #DASTargetSalesProduct sales On p.ProjectId = sales.ProjectId
		WHERE  p.FromDate IS NOT NULL AND p.ToDate IS NOT NULL AND 
		S.InvoiceDate BETWEEN p.FromDate AND  p.ToDate And p.RowCounts = 1
		GROUP BY p.ProjectId , sales.SalesTarget



		INSERT INTO #DASProjectDurationPercentage
		Select Acheived.ProjectId , 
				((CAST(DATEDIFF(DAY, pr.RequestCreatedOn, GETDATE()) AS DECIMAL(5, 2))) / (DATEDIFF(DAY, pr.RequestCreatedOn, DATEADD(MONTH, pr.NoofMonths, pr.RequestCreatedOn ) ))) * 100  as DurationPercentage , 
				(CASE WHEN Acheived.SalesTarget = 0 THEN 0 
					ELSE (Acheived.SalesAchieved * 100) / Acheived.SalesTarget END) as SalesTargetPercentage   From #DASAssocitedProductSales Acheived
		LEFT JOIN #ProjectCTE as pr on Acheived.ProjectId = pr.ProjectId
		Where pr.RowCounts = 1

		
		SELECT p.*,
			 ISNULL(sales.SalesAchieved, 0.00) AS SalesAchieved , duration.DurationPercentage , duration.SalesTargetPercentage
		FROM #ProjectCTE p
		LEFT JOIN #DASAssocitedProductSales  sales ON sales.ProjectId = p.ProjectId
		LEFT JOIN #DASProjectDurationPercentage  duration ON duration.ProjectId = p.ProjectId
		WHERE duration.DurationPercentage > 0 
		  AND (((duration.SalesTargetPercentage - duration.DurationPercentage) / duration.DurationPercentage) * 100) > @DeviationPercentage
		ORDER BY p.AddedOn DESC, p.ReplyAddedOn DESC;


		Drop Table #DASAssocitedProductSales
		Drop Table #DASTargetSalesProduct
		Drop Table #ProjectCTE
		Drop Table #DASProjectDurationPercentage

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

