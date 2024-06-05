IF OBJECT_ID('dbo.DD_SP_GETMedicalStoresAgainstTerritories', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETMedicalStoresAgainstTerritories
END
GO


CREATE PROCEDURE DD_SP_GETMedicalStoresAgainstTerritories
	@TerritoryId INT
AS
BEGIN
	Select PM.MedicalStoreId, R.Retailer, PM.SalesShare, PM.Brick, PM.CityId, C.City from  DAS_DD_Project as P 
INNER JOIN DAS_DD_ProjMedical as PM ON P.ProjectId = PM.ProjectId 
INNER JOIN SS_Retailer AS R ON PM.MedicalStoreId = R.RetailerID
INNER JOIN SS_City AS C ON C.CityID = PM.CityId
Where P.TerritoryId = @TerritoryId
Group by  R.Retailer, PM.MedicalStoreId, PM.SalesShare,PM.Brick, PM.CityId, C.City
END
GO

