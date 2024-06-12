IF OBJECT_ID('dbo.DD_SP_GetMedicalStoreDataReports', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetMedicalStoreDataReports
END
GO
CREATE PROCEDURE DD_SP_GetMedicalStoreDataReports
 @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PM.Brick, R.Retailer, PM.SalesShare  
 FROM DAS_DD_ProjMedical PM
 JOIN SS_Retailer R ON PM.MedicalStoreId  = R.RetailerID
 WHERE 
    PM.Brick IS NOT NULL AND PM.Brick <> ''
    AND PM.ProjectId = @ProjectId;
END
GO