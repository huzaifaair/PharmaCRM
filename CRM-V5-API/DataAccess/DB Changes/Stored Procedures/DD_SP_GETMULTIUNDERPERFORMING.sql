IF OBJECT_ID('dbo.DD_SP_GETMULTIUNDERPERFORMING', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETMULTIUNDERPERFORMING
END
GO


CREATE PROCEDURE DD_SP_GETMULTIUNDERPERFORMING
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
			-- Concatenate TeamIds
			(
				SELECT STRING_AGG(CAST(team.FK_TeamId AS VARCHAR(MAX)), ', ') AS TeamIds
				FROM DAS_DD_ProjTeams team
				WHERE team.FK_DAS_DD_ProjectId = pr.ProjectId
			) AS TeamIds, 
			-- Concatenate TeamNames
			(
					SELECT STRING_AGG(t.Name, ', ') AS TeamNames
					FROM DAS_DD_ProjTeams team
					JOIN SS_TEAM t ON team.FK_TeamId = t.TeamId
					WHERE team.FK_DAS_DD_ProjectId = pr.ProjectId
				) AS TeamNames,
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
				das.NoofMonths, 
				 FORMAT(TRY_PARSE(LEFT(pr.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMMM yyyy') AS TrackingRequest,
				CAST(TRY_PARSE(LEFT(pr.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')as datetime) AS FromDate,
				CAST(ISNULL(DATEADD(MONTH, das.NoofMonths, TRY_PARSE(LEFT(pr.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')), GETDATE())as datetime) AS ToDate,
				ROW_NUMBER() OVER (PARTITION BY pr.ProjectId ORDER BY pr.ProjectId) AS RowCounts 
			FROM DAS_DD_DASProject das
			JOIN  DAS_DD_Project pr ON pr.ProjectId = das.ProjectId
			LEFT JOIN  DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
			LEFT JOIN  SS_TEAM t ON team.FK_TeamId = t.TeamId
			JOIN  DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
			LEFT JOIN  tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
			LEFT JOIN  DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
			LEFT JOIN  DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
			LEFT JOIN  vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
			LEFT JOIN  vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
			WHERE pr.ProjectId IN (
					SELECT pr.ProjectId 
					FROM DAS_DD_Project pr
					LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
					WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)AND 
						( (@TeamId IS NULL OR pr.TeamId = @TeamId) AND (@CreatedBy IS NULL OR pr.CreatedBy = @CreatedBy) )
					GROUP BY pr.ProjectId
					HAVING COUNT(team.FK_TeamId) >= 1
				)
			AND pro.ProductId <> '' AND pro.Value <> 0 AND das.Honorarium != 0
			AND ( (@TeamId IS NULL OR pr.TeamId = @TeamId) AND (@CreatedBy IS NULL OR pr.CreatedBy = @CreatedBy) )
			GROUP BY 
				pr.ProjectId,pr.ProjectName, das.DASId, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, 
				pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, 
				cm.Id, cm.Comment, cm.AddedBy, emp1.Name, cm.AddedOn, cm.Attachment, rcm.Id, rcm.Comment, rcm.AddedBy, rcm.AddedOn, emp2.Name , das.NoofMonths , 
				pr.TrackingRequest  
	)

	SELECT * INTO #ProjectCTE FROM ProjectCTE;
	INSERT INTO #DASTargetSalesProduct
	Select ProjectId ,ISNULL(SUM(Value),0) From DAS_DD_ProjProduct
	Where ProjectId IN (Select distinct(ProjectId) from #ProjectCTE) AND Value > 0
	GROUP By ProjectId


	-- Insert sales data into the temporary table
	INSERT INTO #DASAssocitedProductSales
	SELECT DISTINCT p.ProjectId, ISNULL(SUM(S.Rate), 0) AS SalesAchieved , ISNULL(sales.SalesTarget, 0)
	FROM #ProjectCTE p
	LEFT JOIN SS_Vw_Sales S ON S.[3S ProductID] = p.ProductId AND S.InvoiceDate BETWEEN p.FromDate AND p.ToDate  -- Match sales data within the date range
	LEFT JOIN #DASTargetSalesProduct sales On p.ProjectId = sales.ProjectId
	WHERE  p.FromDate IS NOT NULL AND p.ToDate IS NOT NULL AND  p.RowCounts = 1 
	GROUP BY p.ProjectId , sales.SalesTarget

	INSERT INTO #DASProjectDurationPercentage
	Select Acheived.ProjectId , 
			((CAST(DATEDIFF(DAY, pr.RequestCreatedOn, GETDATE()) AS DECIMAL(5, 2))) / (DATEDIFF(DAY, pr.RequestCreatedOn, DATEADD(MONTH, pr.NoofMonths, pr.RequestCreatedOn ) ))) * 100  as DurationPercentage , 
			IIF(Acheived.SalesTarget != 0, ((Acheived.SalesAchieved * 100) / Acheived.SalesTarget), 0) as SalesTargetPercentage   From #DASAssocitedProductSales Acheived
	LEFT JOIN #ProjectCTE as pr on Acheived.ProjectId = pr.ProjectId
	Where pr.RowCounts = 1

	SELECT p.*, ISNULL(sales.SalesAchieved, 0.00) AS SalesAchieved , duration.DurationPercentage , duration.SalesTargetPercentage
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


		--Shoaib Code Commented by Areeb 2008204
--ORDER BY 
--    cm.AddedOn DESC, 
--    rcm.AddedOn DESC;

	--SELECT 
 --   pr.ProjectId, STRING_AGG(CAST(team.FK_TeamId AS NVARCHAR(MAX)), ', ') AS TeamIds, STRING_AGG(t.Name, ', ') AS TeamNames, pr.TerritoryId, 
 --   ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, pr.CustomerCity, pro.ProductId, pro.Units,  pro.Value, 
 --   das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, cm.Id, cm.Comment, cm.AddedBy, emp1.Name AS Name, cm.AddedOn, 
 --   cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment, rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedByName    
	
	--FROM 
 --   DAS_DD_Project pr
	
	--LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
	--LEFT JOIN SS_TEAM t ON team.FK_TeamId = t.TeamId
	--LEFT JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
	--LEFT JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
	--LEFT JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
	--LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
	--LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
	--LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
	--LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
	--WHERE 
	--	pr.ProjectId IN (
	--	SELECT pr.ProjectId FROM DAS_DD_Project pr
	--		LEFT JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId
	--		WHERE	pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
	--		GROUP BY pr.ProjectId
	--		HAVING COUNT(team.FK_TeamId) > 1
	--	)
	--GROUP BY 
	--	pr.ProjectId, pr.TerritoryId, ter.TerritoryName, pr.SPO_Name, pr.CustomerCode, pr.CustomerName, pr.CustomerSpeciality, 
	--	pr.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, pr.RequestCreatedOn, 
	--	cm.Id, cm.Comment, cm.AddedBy, emp1.Name, cm.AddedOn, cm.Attachment, rcm.Id, rcm.Comment, rcm.AddedBy, rcm.AddedOn, emp2.Name
	--ORDER BY 
	--	cm.AddedOn DESC, 
	--	rcm.AddedOn DESC;


END
GO