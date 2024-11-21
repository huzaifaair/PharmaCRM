IF OBJECT_ID('dbo.DD_SP_GetPendingProjectsInMyTerritories_For_DSM', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingProjectsInMyTerritories_For_DSM
END
GO

CREATE PROCEDURE DD_SP_GetPendingProjectsInMyTerritories_For_DSM
	@TeamId int
	As
	BEGIN

		Select 
			Proj.ProjectId ,Proj.ProjectName , tr.TerritoryId , tr.TerritoryName , 
			Proj.SPO_Name , Proj.CustomerCode as CustomerCode , Proj.CustomerName , Proj.CustomerCity , Proj.CustomerSpeciality ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
			,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
		From DAS_DD_Project AS Proj
		JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId AND tr.TeamId = Proj.TeamId
		LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
		--LEFT JOIN DAS_DD_ProjTeams t ON Proj.ProjectId = t.FK_DAS_DD_ProjectId
		Where Proj.ProjectStatusId  IN(1,2,4,5,6,7) and Proj.TeamId = @TeamId  --and (Proj.UserRole = 'spo' OR Proj.UserRole ='dsm')
		Order By Proj.ProjectId desc

		Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units  , Value  From DAS_DD_ProjProduct as ddProd
		LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
		Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)


		Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
		Where ProductId <> ''


		--select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		--,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		--FROM DAS_DD_Project P
		--JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		--JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		--JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		--JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		--JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		--LEFT JOIN  DAS_DD_CompetitorProduct cmp ON cmp.projectId = p.ProjectId

		--WHERE p.ProjectStatusId IN(1,2,4,5,6,7)and t.FK_TeamId = @TeamId and (p.UserRole = 'spo' OR p.UserRole ='dsm')
		--AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId)
		--ORDER BY p.ProjectId DESC;

	END
GO
