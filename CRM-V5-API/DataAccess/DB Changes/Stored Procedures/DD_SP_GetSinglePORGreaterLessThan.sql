IF OBJECT_ID('dbo.DD_SP_GetSinglePORGreaterLessThan', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetSinglePORGreaterLessThan
END
GO

--Added by : Muhammad Shoaib on 23 May 2024
 
CREATE PROCEDURE DD_SP_GetSinglePORGreaterLessThan
@Amount DECIMAL ,
@ntype INT
AS
BEGIN
	 	IF(@ntype =1)
		SELECT 
			das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime,
			das.NoofMonths,p.ProjectId,br.Brick 
		FROM 
			DAS_DD_DASProject das
			INNER JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
			INNER JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
			INNER JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			INNER JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 
			INNER JOIN  DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
			INNER JOIN  SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
			INNER JOIN  SS_Brick br ON ret.BrickID = br.BrickID 
		WHERE das.ProjectStatusId = 3  AND das.NoofMonths = 1 AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
		AND das.Honorarium > @Amount 

	ELSE IF(@ntype =2)
		SELECT 
			das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime,
			das.NoofMonths,p.ProjectId,br.Brick 
		FROM 
			DAS_DD_DASProject das
			INNER JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
			INNER JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
			INNER JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			INNER JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 
			INNER JOIN  DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
			INNER JOIN  SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
			INNER JOIN  SS_Brick br ON ret.BrickID = br.BrickID 
		WHERE das.ProjectStatusId = 3  AND das.NoofMonths = 1 AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
		AND das.Honorarium < @Amount 
END
GO
