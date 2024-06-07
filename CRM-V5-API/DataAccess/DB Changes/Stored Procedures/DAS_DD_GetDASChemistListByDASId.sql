IF OBJECT_ID('dbo.DAS_DD_GetDASChemistListByDASId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_GetDASChemistListByDASId
END
GO


CREATE PROCEDURE DAS_DD_GetDASChemistListByDASId
    @DasId INT
AS
BEGIN
Select PM.DAS_DD_ProjMedicalId as Id, PM.ProjectId,SR.Retailer as Chemist,SR.RetailerID as RetailerID, C.City, C.CityID, PM.SalesShare, BR.BrickID, BR.Brick
from DAS_DD_DASProject as DP
INNER JOIN DAS_DD_ProjMedical as PM ON DP.ProjectId = PM.ProjectId
INNER JOIN SS_Retailer as SR ON SR.RetailerID = PM.MedicalStoreId
INNER JOIN SS_Brick as BR ON BR.BrickID = SR.BrickID 
INNER JOIN SS_City as C ON C.CityID = BR.CityID
Where DP.DasId = @DasId;
END
GO
