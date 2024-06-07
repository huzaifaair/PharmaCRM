IF OBJECT_ID('dbo.DD_SP_GetPendingProjectsAtMyEnd', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
END
GO

CREATE PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
	@projectStatusId INT 
AS
	BEGIN
			Select P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID,  cp.ProductId as CP_ID ,
			cp.ProductName as CP_NAME, cp.Units as Units, tr.TerritoryName,
			p.SPO_Name, p.RequestCreatedOn, p.CustomerName,	p.CustomerSpeciality, p.CustomerCity, 
			SS_Product_Setup.Product, pr.Units, pr.Value, st.Name

			FROM DAS_DD_Project AS P

			LEFT JOIN DAS_DD_ProjProduct Pr ON  P.ProjectId = pr.ProjectId
			LEFT JOIN DAS_DD_ProjTeams Prt ON  p.ProjectId = Prt.FK_DAS_DD_ProjectId
			LEFT JOIN DAS_DD_CompetitorProduct cp ON  cp.ProductId = pr.ProductId And cp.projectId  = pr.ProjectId
			LEFT JOIN tblTerritoryMasterNew tr ON p.TerritoryId = tr.TerritoryId	
			LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
			LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
			LEFT JOIN SS_Team  St ON t.FK_TeamId= st.TeamId

			WHERE P.ProjectStatusId = @projectStatusId	
			And SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId)
			And SS_Product_Setup.ProductID = Pr.ProductId

	END;
GO
