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
		,cf.IsRefused , cf.UploadedOn AS RefusalDate
		FROM DAS_DD_DASProject das
		LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 1)
		LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		LEFT JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		LEFT JOIN vEmployeeAll em ON trans.EmpId = em.EmpId
		
		ORDER BY das.DASId DESC

	END
	ELSE
	BEGIN

		SELECT das.DASId, das.SPO_Name, das.CustomerName,das.CustomerCity,das.TerritoryId,das.TeamId,t.Name as TeamName,tr.TerritoryName, das.Honorarium ,cf.UploadConsent
		,trans.DataEntryDateTime , em.Name, cf.IsRefused ,cf.UploadedOn AS UploadedDate

		FROM DAS_DD_DASProject das
		INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 0)
		LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
		LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		LEFT JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		LEFT JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

		ORDER BY das.DASId DESC

	END
END
GO

