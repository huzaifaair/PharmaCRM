IF OBJECT_ID('dbo.DD_SP_GetPendingProjectsInMyTerritories', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingProjectsInMyTerritories
END
GO

CREATE PROCEDURE DD_SP_GetPendingProjectsInMyTerritories
	@TeamId int,
	@Status INT = 0
	As
	BEGIN

	Select 
			Proj.ProjectId ,Proj.ProjectName , tr.TerritoryId , tr.TerritoryName , 
			Proj.SPO_Name , Proj.CustomerCode as CustomerCode , Proj.CustomerName , Proj.CustomerCity , Proj.CustomerSpeciality ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
			,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
		From DAS_DD_Project AS Proj
		JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId  AND tr.TeamId = Proj.TeamId
		LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
		Where Proj.ProjectStatusId  IN(1,2) and Proj.TeamId = @TeamId
		AND (NOT EXISTS (
				SELECT 1 
				FROM DAS_DD_DASProject DAS
				WHERE DAS.ProjectId = Proj.ProjectId
				)
				OR EXISTS (
					SELECT 1
					FROM DAS_DD_DASProject DAS
					WHERE DAS.ProjectId = Proj.ProjectId
					AND DAS.ProjectStatusId <= @Status
				))
		Order By Proj.ProjectId desc

		Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units  , Value  From DAS_DD_ProjProduct as ddProd
		LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
		Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)


		Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
		Where ProductId <> ''
		
	END
	
GO

