
IF OBJECT_ID('dbo.DD_SP_DoctorChequeUnderApproval_ShowAll', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorChequeUnderApproval_ShowAll
END
GO

CREATE PROCEDURE DD_SP_DoctorChequeUnderApproval_ShowAll
AS
BEGIN

	  WITH LatestTransaction AS (
		  SELECT trans.Code AS DASId, 
				 MAX(trans.DataEntryDateTime) AS RecentDataEntryDateTime,
		   MAX(trans.EmpId) AS RecentEmpId
		  FROM DAS_DD_TransactionLogTAB trans  Where Status = 3
		  GROUP BY trans.Code
	  )
	SELECT P.DASId, P.DASCode, emp.Name AS CreatedBy, DP.CreatedOn,  lt.RecentDataEntryDateTime AS DataEntryDateTime, ( select Name from vEmployeeAll Where EmpId = lt.RecentEmpId) AS FinalApprovalBy, trans.EmpRole, P.Honorarium, 
     P.TitleofAccount, V.Amount, V.Vendorname, V.LastSavedBy, V.LastSavedOn,
     (select Name from vEmployeeAll Where EmpId = P.UpdatedBy) as checquedUpdatedBy, P.UpdatedOn as checquedUpdatedOn
     FROM DAS_DD_DASProject P
     LEFT JOIN DAS_DD_Project DP ON DP.ProjectId = P.ProjectId
	 LEFT JOIN LatestTransaction lt ON P.DASId = lt.DASId
     LEFT JOIN DAS_DD_DASVendorQuotation V ON V.DASId = P.DASId AND IsRecommended = 1
     LEFT JOIN vEmployeeAll emp ON DP.CreatedBy = emp.EmpId
     LEFT JOIN DAS_DD_TransactionLogTAB trans ON P.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime AND trans.EmpId = lt.RecentEmpId
	 GROUP BY P.DASId, P.DASCode, emp.Name, DP.CreatedOn,lt.RecentDataEntryDateTime, lt.RecentEmpId,  trans.EmpRole, P.Honorarium, 
         P.TitleofAccount,  V.Amount, V.Vendorname, V.LastSavedBy, V.LastSavedOn,P.UpdatedBy, P.UpdatedOn;
END
GO
