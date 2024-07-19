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
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(1,2,4,5,6,7)and t.FK_TeamId = @TeamId and (p.UserRole = 'spo' OR p.UserRole ='dsm')
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId)
		ORDER BY p.ProjectId DESC;

	END
GO
