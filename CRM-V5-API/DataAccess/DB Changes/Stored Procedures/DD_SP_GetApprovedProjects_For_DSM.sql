IF OBJECT_ID('dbo.DD_SP_GetApprovedProjects_For_DSM', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetApprovedProjects_For_DSM
END
GO

CREATE PROCEDURE DD_SP_GetApprovedProjects_For_DSM
@TeamId INT,
@ProjectStatusIds INT = 0,
@LoginUserID INT = NULL
As
BEGIN

	Select 
		Proj.ProjectId ,Proj.ProjectName , tr.TerritoryId , tr.TerritoryName , 
		Proj.SPO_Name , Proj.CustomerCode as CustomerCode , Proj.CustomerName , Proj.CustomerCity , Proj.CustomerSpeciality ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
		,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
	From DAS_DD_Project AS Proj
	LEFT JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId
	LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
	--LEFT JOIN DAS_DD_ProjTeams t ON Proj.ProjectId = t.FK_DAS_DD_ProjectId
	WHERE  Proj.ProjectStatusId = @ProjectStatusIds --IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ',')) 
	AND tr.TerritoryId <> '' AND CreatedBy = @LoginUserID 
	AND Proj.RequestCreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1) AND Proj.RequestCreatedOn <= GETDATE()
	--AND (Proj.UserRole = 'dsm' OR Proj.UserRole = 'spo')
	--and t.FK_TeamId = @TeamId 
	Order By Proj.ProjectId desc


	Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units  , Value  From DAS_DD_ProjProduct as ddProd
	LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
	Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)


	Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
	Where ProductId <> ''
	--SELECT 
 --   ProjectId, TerritoryId, TerritoryName, SPO_Name, CustomerName, CustomerSpeciality, CustomerCity,
 --   RequestCreatedOn, CreatedBy, ProductID, Product, Units, Value, CMP_NAME, CMP_UNITS, Name, ProjectStatusId
	--FROM (
 --   SELECT 
 --       P.ProjectId, P.TerritoryId, tr.TerritoryName, P.SPO_Name, P.CustomerName, P.CustomerSpeciality,
 --       P.CustomerCity, P.RequestCreatedOn, P.CreatedBy, prs.ProductID, prs.Product, prod.Units, prod.Value,
 --       cmp.ProductName AS CMP_NAME, cmp.Units AS CMP_UNITS, tm.Name, P.ProjectStatusId,
 --       ROW_NUMBER() OVER (PARTITION BY P.ProjectId ORDER BY P.ProjectId DESC) AS row_num
 --   FROM 
 --       DAS_DD_Project P
 --       LEFT JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
 --       LEFT JOIN DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
 --       LEFT JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
 --       LEFT JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
 --       LEFT JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
 --       LEFT JOIN DAS_DD_CompetitorProduct cmp ON cmp.projectId = p.ProjectId
 --   WHERE 
 --       P.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ','))
 --       AND P.TeamId = @TeamId
 --       AND (P.UserRole = 'dsm' OR P.UserRole = 'spo')
 --       AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId)
	--	) AS subquery
	--	WHERE 
	--		row_num = 1
	--	ORDER BY 
	--		ProjectId DESC;  -- Display results in descending order of ProjectId
END
GO


