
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
    FROM DAS_DD_TransactionLogTAB trans  Where Status = 3
    GROUP BY trans.Code
	),
	FilteredVendorQuotation AS (
		SELECT V.*, 
			   ROW_NUMBER() OVER (PARTITION BY V.DASId ORDER BY V.Amount ASC) AS RowNum
		FROM DAS_DD_DASVendorQuotation V
		WHERE V.IsRecommended = 0
	)
	SELECT P.DASId,P.DASCode,emp.Name AS CreatedBy,DP.CreatedOn,lt.RecentDataEntryDateTime AS DataEntryDateTime,( select Name from vEmployeeAll Where EmpId = lt.RecentEmpId) AS FinalApprovalBy,
	trans.EmpRole,P.Honorarium,P.TitleofAccount,FQ.Amount,FQ.VendorName, FQ.LastSavedBy,FQ.LastSavedOn,
	(select Name from vEmployeeAll Where EmpId = P.UpdatedBy) as checquedUpdatedBy, P.UpdatedOn as checquedUpdatedOn
	FROM DAS_DD_DASProject AS P
	LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
	LEFT JOIN LatestTransaction lt ON P.DASId = lt.DASId
	LEFT JOIN vEmployeeAll AS emp ON DP.CreatedBy = emp.EmpId
	LEFT JOIN DAS_DD_TransactionLogTAB AS trans ON P.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime AND trans.EmpId = lt.RecentEmpId
	LEFT JOIN FilteredVendorQuotation FQ ON P.DASId = FQ.DASId AND FQ.RowNum = 1 
	WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND P.DASId IN(
	SELECT DASId FROM DAS_DD_DASVendorQuotation GROUP BY DASId HAVING SUM(CASE WHEN IsRecommended = 1 THEN 1 ELSE 0 END) = 0)
	Group by P.DASId,P.DASCode,emp.Name,DP.CreatedOn,lt.RecentDataEntryDateTime,lt.RecentEmpId,trans.EmpRole,P.Honorarium,P.TitleofAccount,FQ.Amount,
         FQ.VendorName,FQ.LastSavedBy,FQ.LastSavedOn, P.UpdatedBy,P.UpdatedOn
END
GO
