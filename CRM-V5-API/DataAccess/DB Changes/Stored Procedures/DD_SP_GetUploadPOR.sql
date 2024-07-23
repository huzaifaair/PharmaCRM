IF OBJECT_ID('dbo.DD_SP_GetUploadPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUploadPOR
END
GO

CREATE PROCEDURE DD_SP_GetUploadPOR
AS
BEGIN

	SELECT das.DASId, das.DASCode, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name,
    das.CustomerName, das.CustomerCity, das.Honorarium, por.UploadedOn, por.UploadConsent AS Proof, por.UploadedOn ,
    (SELECT TOP 1 trans.DataEntryDateTime 
		FROM DAS_DD_TransactionLogTAB trans
		WHERE trans.Code = das.DASId 
		ORDER BY trans.DataEntryDateTime DESC) AS DataEntryDateTime,
	(SELECT TOP 1 B.Brick
		 FROM DAS_DD_ProjMedical AS PM
		 LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
		 LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID     
	WHERE PM.ProjectId = p.ProjectId ) AS Brick 
	FROM DAS_DD_DASProject das 
	LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId 
	LEFT JOIN SS_TEAM tm ON das.TeamId = tm.TeamId
	LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId		
	LEFT JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 0
	WHERE das.ProjectStatusId = 3
	AND das.NoofMonths > 1
	AND por.UploadConsent IS NOT NULL
	ORDER BY das.DASId DESC;
END