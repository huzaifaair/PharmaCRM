
IF OBJECT_ID('dbo.DD_SP_GETPENDINGMULTIPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETPENDINGMULTIPOR
END
GO



CREATE PROCEDURE DD_SP_GETPENDINGMULTIPOR
AS
BEGIN
    
	SELECT 
        das.DASId, das.TeamId,tm.Name as TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, 
		das.Honorarium,  das.MonthlyInstallments as NoofMonths, p.ProjectId,
		(SELECT TOP 1 trans.DataEntryDateTime 
		 FROM DAS_DD_TransactionLogTAB trans
		 WHERE trans.Code = das.DASId 
		 ORDER BY trans.DataEntryDateTime DESC) AS DataEntryDateTime,
		(SELECT TOP 1 B.Brick
		 FROM DAS_DD_ProjMedical AS PM
		 LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
		 LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID     
		 WHERE PM.ProjectId = p.ProjectId ) AS Brick 

    FROM 
        DAS_DD_DASProject das
    LEFT JOIN   SS_TEAM tm ON das.TeamId = tm.TeamId
    LEFT JOIN   tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
    LEFT JOIN   DAS_DD_Project p ON das.ProjectId = p.ProjectId 
    WHERE 
        das.ProjectStatusId = 3 
        AND das.MonthlyInstallments > 1 		
		AND (das.NoofMonths > (SELECT count(*) UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId AND UploadConsent IS NOT NULL) OR NOT EXISTS (Select DASId FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId ) )
	ORDER BY das.DASId DESC



END
GO
