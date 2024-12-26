IF OBJECT_ID('dbo.DD_SP_GetRejectProjects_For_SPO', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRejectProjects_For_SPO
END
GO

CREATE PROCEDURE DD_SP_GetRejectProjects_For_SPO
@TeamId INT,
@ProjectStatusIds INT = 0,
@LoginUserID INT = NULL
AS
	BEGIN

	Select 
			Proj.ProjectId ,Proj.ProjectName , tr.TerritoryId , tr.TerritoryName , 
			Proj.SPO_Name , Proj.CustomerCode as CustomerCode , Proj.CustomerName , Proj.CustomerCity , Proj.CustomerSpeciality ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
			,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
		From DAS_DD_Project AS Proj
		LEFT JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId
		LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
		WHERE   Proj.ProjectStatusId = @ProjectStatusIds AND Proj.TeamId = @TeamId AND Proj.UserRole = 'spo'
		AND tr.TerritoryId <> '' --AND CreatedBy = @LoginUserID
		AND Proj.RequestCreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1) AND Proj.RequestCreatedOn <= GETDATE()
		Order By Proj.ProjectId desc

		Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units  , Value  From DAS_DD_ProjProduct as ddProd
		LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
		Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)


		Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
		Where ProductId <> ''

	END
GO


