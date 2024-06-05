IF OBJECT_ID('dbo.DD_SP_GetApprovedProjects_For_DSM', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetApprovedProjects_For_DSM
END
GO


CREATE PROCEDURE DD_SP_GetApprovedProjects_For_DSM
As
BEGIN
	SELECT DISTINCT
    P.ProjectId, P.TerritoryId, tr.TerritoryName,
    P.SPO_Name, P.CustomerName,P.CustomerSpeciality, P.CustomerCity, P.RequestCreatedOn, P.CreatedBy,
	prs.ProductID, prs.Product, prod.ProjectId AS ProdProjectId, prod.Units, prod.Value,
    cmp.ProductId AS CmpProductId, cmp.ProductName AS CMP_NAME,cmp.Units AS CMP_UNITS, tm.Name AS TeamName, P.ProjectStatusId
FROM 
    DAS_DD_Project P
INNER JOIN 
    tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
INNER JOIN 
    DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
INNER JOIN 
    SS_Product_Setup prs ON prod.ProductId = prs.ProductID
INNER JOIN 
    DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
INNER JOIN 
    SS_Team tm ON t.FK_TeamId = tm.TeamId
INNER JOIN 
    DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
WHERE 
    P.ProjectStatusId IN (1, 3, 4, 5, 6, 7, 8) 
    AND (P.UserRole = 'dsm' OR P.UserRole = 'spo')
    AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

END
GO
