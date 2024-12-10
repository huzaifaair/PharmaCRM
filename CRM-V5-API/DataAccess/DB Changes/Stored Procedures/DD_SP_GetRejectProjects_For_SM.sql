IF OBJECT_ID('dbo.DD_SP_GetRejectProjects_For_SM', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRejectProjects_For_SM
END
GO


CREATE PROCEDURE DD_SP_GetRejectProjects_For_SM
	@TeamId INT,
	@ProjectStatusIds VARCHAR(50) = ''
	As
	BEGIN
		Select 
					Proj.ProjectId ,Proj.ProjectName , tr.TerritoryId , tr.TerritoryName , 
					Proj.SPO_Name , Proj.CustomerCode as CustomerCode , Proj.CustomerName , Proj.CustomerCity , Proj.CustomerSpeciality ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
					,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
				From DAS_DD_Project AS Proj
				LEFT JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId
				LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
					WHERE Proj.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ',')) 
					 AND Proj.TeamId = @TeamId
					Order By Proj.ProjectId desc

				Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units  , Value  From DAS_DD_ProjProduct as ddProd
				LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
				Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)


				Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
				Where ProductId <> ''
END
GO

