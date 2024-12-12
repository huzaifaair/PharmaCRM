
IF OBJECT_ID('dbo.DD_SP_DoctorChequeUnderApproval', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorChequeUnderApproval
END
GO

CREATE PROCEDURE DD_SP_DoctorChequeUnderApproval
@TeamId nvarchar(max) = null
AS
BEGIN
	WITH LatestTransaction AS (
    SELECT trans.Code AS DASId, 
           MAX(trans.DataEntryDateTime) AS RecentDataEntryDateTime,
		   MAX(trans.EmpId) AS RecentEmpId
    FROM DAS_DD_TransactionLogTAB trans  Where Status = 3
    GROUP BY trans.Code
	)
	SELECT P.DASId,P.DASCode,emp.Name AS CreatedBy,DP.CreatedOn,lt.RecentDataEntryDateTime AS DataEntryDateTime,( select Name from vEmployeeAll Where EmpId = lt.RecentEmpId) AS FinalApprovalBy,
	trans.EmpRole,P.Honorarium,P.TitleofAccount,NULL as Amount,NULL as VendorName, NULL as LastSavedBy,NULL as LastSavedOn,
	(select Name from vEmployeeAll Where EmpId = P.UpdatedBy) as checquedUpdatedBy, P.UpdatedOn as checquedUpdatedOn
	FROM DAS_DD_DASProject AS P
	LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
	LEFT JOIN LatestTransaction lt ON P.DASId = lt.DASId
	LEFT JOIN vEmployeeAll AS emp ON DP.CreatedBy = emp.EmpId
	INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
	INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
	LEFT JOIN DAS_DD_TransactionLogTAB AS trans ON P.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime AND trans.EmpId = lt.RecentEmpId
	WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND P.DASId NOT IN( SELECT DASId FROM DAS_DD_DASVendorQuotation) AND
	 (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
	Group by P.DASId,P.DASCode,emp.Name,DP.CreatedOn,lt.RecentDataEntryDateTime,lt.RecentEmpId,trans.EmpRole,P.Honorarium,P.TitleofAccount, P.UpdatedBy,P.UpdatedOn
END
GO
