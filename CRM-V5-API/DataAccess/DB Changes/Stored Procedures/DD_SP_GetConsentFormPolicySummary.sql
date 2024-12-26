-- added by : Muhammad Shoaib on 17 April 2024
IF OBJECT_ID('dbo.DD_SP_GetConsentFormPolicySummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetConsentFormPolicySummary
END
GO

CREATE PROCEDURE DD_SP_GetConsentFormPolicySummary
	@nsType int = 0,
	@teamId int = 0
AS 
BEGIN
	IF @nsType = 0
	BEGIN
		
			SELECT das.DASId,das.DASCode,t.TeamId, t.Name as TeamName ,tr.TerritoryId,tr.TerritoryName,das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium ,Apptrans.DataEntryDateTime, cf.Refusal , em.Name, reftrans.DataEntryDateTime as DataEntryDateTime
			,cf.IsRefused , cf.UploadedOn AS RefusalDate
			FROM DAS_DD_DASProject das
			INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 1)
			LEFT JOIN DAS_DD_Project proj ON das.ProjectId = proj.ProjectId
			LEFT JOIN SS_Team t ON ISNULL(das.TeamId , proj.TeamId) = t.TeamId
			LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
			LEFT JOIN DAS_DD_TransactionLogTAB Apptrans ON das.DASId = Apptrans.Code AND (Apptrans.FormId = 6 OR Apptrans.FormId = 1) AND Apptrans.Status = 3
			LEFT JOIN DAS_DD_TransactionLogTAB reftrans ON cf.Id = reftrans.Code AND reftrans.FormId = 3 
			LEFT JOIN vEmployeeAll em ON Apptrans.EmpId = em.EmpId
			WHERE   Apptrans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = Apptrans.Code AND (FormId = 6 OR FormId = 1))
			AND das.TeamId = @teamId
			ORDER BY cf.Id desc

	END
	ELSE
	BEGIN

		SELECT das.DASId,das.DASCode, das.SPO_Name, das.CustomerName,das.CustomerCity,das.TerritoryId,ISNULL(das.TeamId , proj.TeamId) AS TeamId ,t.Name as TeamName,tr.TerritoryName, das.Honorarium ,cf.UploadConsent
		,Apptrans.DataEntryDateTime , em.Name
		, cf.IsRefused ,cf.UploadedOn AS UploadedDate

		FROM DAS_DD_DASProject das
		INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 0)
		LEFT JOIN DAS_DD_Project proj ON das.ProjectId = proj.ProjectId
		LEFT JOIN SS_Team t ON ISNULL(das.TeamId , proj.TeamId) = t.TeamId
		LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		LEFT JOIN DAS_DD_TransactionLogTAB Apptrans ON das.DASId = Apptrans.Code AND(Apptrans.FormId = 6 OR Apptrans.FormId = 1) AND Apptrans.Status = 3
		LEFT JOIN DAS_DD_TransactionLogTAB reftrans ON cf.Id = reftrans.Code AND reftrans.FormId = 3 
		LEFT JOIN vEmployeeAll em ON Apptrans.EmpId = em.EmpId
		WHERE   Apptrans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = Apptrans.Code AND (FormId = 6 OR FormId = 1))
		AND das.TeamId = @teamId
		ORDER BY cf.Id desc

	END
END
GO

