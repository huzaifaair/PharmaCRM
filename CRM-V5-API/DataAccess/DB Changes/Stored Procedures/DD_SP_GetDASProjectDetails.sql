IF OBJECT_ID('dbo.DD_SP_GetDASProjectDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASProjectDetails
END
GO

--added by : Muhammad Shoaib On 14 May 2024


CREATE PROCEDURE DD_SP_GetDASProjectDetails 
AS
BEGIN
    SET NOCOUNT ON;
		SELECT 
			das.DASId, das.SPO_Name, das.CustomerName,
			das.CustomerCity,    das.TerritoryId,    das.TeamId,
			t.Name AS TeamName,    tr.TerritoryName,     das.Honorarium, 
			MAX(trans.DataEntryDateTime) AS DataEntryDateTime,     das.TitleofAccount,    das.Beneficiary,    das.PaymentMode
		FROM 
			DAS_DD_DASProject das
		INNER JOIN 
			SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN 
			tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN 
			DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code And trans.Status = 3 aNd trans.FormId = 2
		INNER JOIN 
			vEmployeeAll em ON trans.EmpId = em.EmpId
		WHERE 
			das.ProjectStatusId = 3 
			AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId)
		GROUP BY 
			das.DASId, das.SPO_Name, das.CustomerName, das.CustomerCity, das.TerritoryId, das.TeamId, t.Name, tr.TerritoryName, das.Honorarium, das.TitleofAccount, das.Beneficiary,das.PaymentMode
		ORDER BY 
			das.DASId ASC;
END
GO

