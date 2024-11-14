
IF OBJECT_ID('dbo.DD_SP_GetProofOfReceiptData', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProofOfReceiptData
END
GO

CREATE PROCEDURE DD_SP_GetProofOfReceiptData
@ProofType INT 
AS
BEGIN
    -- Add debugging message
    PRINT 'ProofType: ' + CAST(@ProofType AS VARCHAR(10));

    IF @ProofType = 1
    BEGIN
        PRINT 'Executing ProofType 1 Query';
        SELECT das.DASId,das.DASCode, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, 			
			das.Honorarium, por.uploadedOn as UploadedOn , por.UploadConsent AS Proof,
			(SELECT TOP 1 trans.DataEntryDateTime f
			FROM DAS_DD_TransactionLogTAB trans
			WHERE trans.Code = das.DASId and  trans.FormId = 6 And trans.Status = 3
			ORDER BY trans.DataEntryDateTime DESC) AS DataEntryDateTime,		
			(SELECT TOP 1 B.Brick
				 FROM DAS_DD_ProjMedical AS PM
				 LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
				 LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID     
			WHERE PM.ProjectId = p.ProjectId ) AS Brick 
        FROM  DAS_DD_DASProject das
        LEFT JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID
        LEFT JOIN SS_TEAM tm ON das.TeamId = tm.TeamId 
        LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId 
        WHERE 
            das.ProjectStatusId = 3 
			And Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId AND por.IsRefused = 0 )
		ORDER BY das.DASId DESC
    END
    ELSE
    BEGIN
        PRINT 'Executing ProofType 2 Query';
        SELECT 
            das.DASId,das.DASCode, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, 
			das.Honorarium, por.uploadedOn, por.Refusal AS Proof,
		
		(SELECT TOP 1 trans.DataEntryDateTime f
			FROM DAS_DD_TransactionLogTAB trans
			WHERE trans.Code = das.DASId and  trans.FormId = 6 And trans.Status = 3
			ORDER BY trans.DataEntryDateTime DESC) AS DataEntryDateTime,
		
		(SELECT TOP 1 B.Brick
			 FROM DAS_DD_ProjMedical AS PM
			 LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
			 LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID     
		WHERE PM.ProjectId = p.ProjectId ) AS Brick 
        FROM DAS_DD_DASProject das
        LEFT JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID 
        LEFT JOIN SS_TEAM tm ON das.TeamId = tm.TeamId 
        LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId      
        WHERE
            das.ProjectStatusId = 3
			And Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId AND por.IsRefused = 1)
		ORDER BY das.DASId DESC

    END
END
GO

