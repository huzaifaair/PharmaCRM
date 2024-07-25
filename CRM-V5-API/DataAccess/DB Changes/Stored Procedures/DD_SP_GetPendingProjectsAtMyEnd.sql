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
		WITH ProjectData AS (
		SELECT 
			P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID, cp.ProductId AS CP_ID, cp.ProductName AS CP_NAME, cp.Units AS CP_Units, 
			tr.TerritoryId, tr.TerritoryName, P.SPO_Name, P.RequestCreatedOn, P.CustomerName, P.CustomerSpeciality, P.CustomerCity, 
			SS_Product_Setup.Product, Pr.Units AS Pr_Units, Pr.Value, st.Name, med.SalesShare AS SaleShare,
			ROW_NUMBER() OVER (PARTITION BY P.ProjectId ORDER BY SS_Product_Setup.FiscalYearToDate DESC) AS row_num
			FROM DAS_DD_Project AS P
			LEFT JOIN DAS_DD_ProjProduct Pr ON P.ProjectId = Pr.ProjectId
			LEFT JOIN DAS_DD_ProjTeams Prt ON P.ProjectId = Prt.FK_DAS_DD_ProjectId
			LEFT JOIN DAS_DD_CompetitorProduct cp ON cp.projectId = p.ProjectId
			LEFT JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
			LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
			LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
			LEFT JOIN SS_Team St ON t.FK_TeamId = St.TeamId
			lEFT JOIN DAS_DD_ProjMedical med ON med.ProjectId = p.ProjectId 
			WHERE P.ProjectStatusId = 2
			AND SS_Product_Setup.FiscalYearToDate = (
				SELECT MAX(FiscalYearToDate) 
				FROM SS_Product_Setup 
				WHERE SS_Product_Setup.ProductID = Pr.ProductId
			)
		)
		SELECT 
		ProjectId, DAS_DD_ProjTeams, ProductID, CP_ID, CP_NAME, CP_Units, TerritoryId, TerritoryName, SPO_Name, RequestCreatedOn, CustomerName, CustomerSpeciality, 
		CustomerCity, Product, Pr_Units, Value, Name, SaleShare
		FROM ProjectData
		WHERE row_num = 1
		ORDER BY 
		ProjectId DESC;
	END;
GO
