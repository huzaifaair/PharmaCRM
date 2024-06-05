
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
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium, trans.DataEntryDateTime, por.uploadedOn, por.UploadConsent AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused IS NULL 
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId 
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code AND trans.FormId = 5
        WHERE 
            das.ProjectStatusId = 3;
    END
    ELSE
    BEGIN
        PRINT 'Executing ProofType 2 Query';
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium,
			trans.DataEntryDateTime, por.uploadedOn, por.Refusal AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 1
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code AND trans.FormId = 5
        WHERE
            das.ProjectStatusId = 3 

    END
END
GO;