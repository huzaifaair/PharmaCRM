
IF OBJECT_ID('dbo.DD_SP_DoctorChequeUnderApproval', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorChequeUnderApproval
END
GO

CREATE PROCEDURE DD_SP_DoctorChequeUnderApproval	
AS
BEGIN
	WITH LatestTransaction AS (
    SELECT trans.Code AS DASId, 
           MAX(trans.DataEntryDateTime) AS RecentDataEntryDateTime,
		   MAX(trans.EmpId) AS RecentEmpId
    FROM DAS_DD_TransactionLogTAB trans
    GROUP BY trans.Code
	)
	SELECT P.DASId,P.DASCode,emp.Name AS CreatedBy,P.CreatedOn,lt.RecentDataEntryDateTime AS DataEntryDateTime,( select Name from vEmployeeAll Where EmpId = lt.RecentEmpId) AS FinalApprovalBy,
	trans.EmpRole,P.Honorarium,P.TitleofAccount,V.Amount,V.Vendorname, v.LastSavedBy,v.LastSavedOn,
	(select Name from vEmployeeAll Where EmpId = P.UpdatedBy) as checquedUpdatedBy, P.UpdatedOn as checquedUpdatedOn
	FROM DAS_DD_DASProject AS P
	LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
	LEFT JOIN DAS_DD_DASVendorQuotation AS V ON V.DASId = P.DASId
	LEFT JOIN LatestTransaction lt ON P.DASId = lt.DASId
	LEFT JOIN vEmployeeAll AS emp ON P.CreatedBy = emp.EmpId
	LEFT JOIN DAS_DD_TransactionLogTAB AS trans ON P.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime AND trans.EmpId = lt.RecentEmpId
	WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND P.DASId IN(
	SELECT DASId FROM DAS_DD_DASVendorQuotation GROUP BY DASId HAVING SUM(CASE WHEN IsRecommended = 1 THEN 1 ELSE 0 END) = 0)
	Group by P.DASId,P.DASCode,emp.Name,P.CreatedOn,lt.RecentDataEntryDateTime,lt.RecentEmpId,trans.EmpRole,P.Honorarium,P.TitleofAccount,V.Amount,V.Vendorname,
	v.LastSavedBy,v.LastSavedOn, P.UpdatedBy,P.UpdatedOn
END
GO
