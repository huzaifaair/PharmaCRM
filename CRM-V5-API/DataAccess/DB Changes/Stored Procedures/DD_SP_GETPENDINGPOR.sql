IF OBJECT_ID('dbo.DD_SP_GETPENDINGPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETPENDINGPOR
END
GO

CREATE PROCEDURE DD_SP_GETPENDINGPOR
AS
BEGIN

	SELECT das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, 
		das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime, das.NoofMonths,p.ProjectId, 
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
		LEFT JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
		LEFT JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
		LEFT JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
		LEFT JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 		
	WHERE das.ProjectStatusId = 3  AND das.MonthlyInstallments = 1 
	AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
	AND trans.DataEntryDateTime = (Select MAX(DataEntryDateTime) from DAS_DD_TransactionLogTAB Where Code = das.DASId)
	ORDER BY das.DASId DESC
END 
GO
