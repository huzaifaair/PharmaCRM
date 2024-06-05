-- added by : Muhammad Shoaib on 17 April 2024
IF OBJECT_ID('dbo.DD_SP_GetConsentFormPolicySummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetConsentFormPolicySummary
END
GO

CREATE PROCEDURE DD_SP_GetConsentFormPolicySummary
	@nsType int = 0
AS 
BEGIN

	IF @nsType = 0
	BEGIN
		
		SELECT das.DASId,t.TeamId, t.Name as TeamName ,tr.TerritoryId,tr.TerritoryName,das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium ,trans.DataEntryDateTime, cf.Refusal , em.Name, trans.DataEntryDateTime as RefusalDate
		,IsRefused
		FROM DAS_DD_DASProject das
		INNER JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN DAS_DD_InsertConsentPolicy cf  ON das.DASId = cf.DAS_ID AND das.ProjectStatusId = 3 AND cf.IsRefused = 1
		INNER JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		INNER JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

	END
	ELSE
	BEGIN

		SELECT das.DASId, das.SPO_Name, das.CustomerName,das.CustomerCity,das.TerritoryId,das.TeamId,t.Name as TeamName,tr.TerritoryName, das.Honorarium ,cf.UploadConsent
		,trans.DataEntryDateTime , em.Name,IsRefused

		FROM DAS_DD_DASProject das
		INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.UploadConsent IS NOT NULL)
		INNER JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		INNER JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

	END
END
GO

