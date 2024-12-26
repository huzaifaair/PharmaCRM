
IF OBJECT_ID('dbo.DD_SP_DoctorChequeRequestForCheque', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorChequeRequestForCheque
END
GO


CREATE PROCEDURE DD_SP_DoctorChequeRequestForCheque
@TeamId nvarchar(max) = null
AS
BEGIN
    WITH LatestTransaction AS (
      --  SELECT trans.Code AS DASId, 
      --         MAX(trans.DataEntryDateTime) AS RecentDataEntryDateTime,
			   --MAX(trans.EmpId) AS RecentEmpId
      --  FROM DAS_DD_TransactionLogTAB trans
      --  GROUP BY trans.Code
		SELECT trans.Code AS DASId, 
                trans.DataEntryDateTime AS RecentDataEntryDateTime,
				trans.FormId as RecentFormId,
			   trans.EmpId AS RecentEmpId
        FROM DAS_DD_TransactionLogTAB trans
		Where trans.FormId In (1 , 6)
    ),
	FilteredVendorQuotation AS (
	SELECT V.*, 
		   ROW_NUMBER() OVER (PARTITION BY V.DASId ORDER BY V.Amount ASC) AS RowNum
	FROM DAS_DD_DASVendorQuotation V
	WHERE V.IsRecommended = 0
	)
    SELECT ds.DASId,ds.DASCode, emp.Name AS CreatedBy, pr.CreatedOn, lt.RecentDataEntryDateTime AS DataEntryDateTime, ( select Name from vEmployeeAll Where EmpId = lt.RecentEmpId) AS FinalApprovalBy, trans.EmpRole, 
       ds.Honorarium, ds.TitleofAccount, FQ.Vendorname, FQ.Amount,( select Name from vEmployeeAll Where EmpId = ds.UpdatedBy) as checquedUpdatedBy, ds.UpdatedOn as checquedUpdatedOn,
	   FQ.LastSavedBy, FQ.LastSavedOn, (SELECT Amount FROM DAS_DD_DASVendorQuotation WHERE DASId = ds.DASId AND IsRecommended = 1) AS RecommendedAmount
	FROM DAS_DD_DASProject ds
	LEFT JOIN DAS_DD_Project pr ON pr.ProjectId = ds.ProjectId 
	LEFT JOIN vEmployeeAll emp ON pr.CreatedBy = emp.EmpId 
	 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = ds.TerritoryId
	 INNER JOIN SS_Team as team ON ds.TeamId = team.TeamId
	LEFT JOIN LatestTransaction lt ON ds.DASId = lt.DASId
	LEFT JOIN FilteredVendorQuotation FQ ON ds.DASId = FQ.DASId AND FQ.RowNum = 1 
	LEFT JOIN DAS_DD_TransactionLogTAB trans ON ds.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime AND trans.EmpId = lt.RecentEmpId
	WHERE ds.ProjectStatusId = 3 AND  (@TeamId IS NULL OR ds.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
	GROUP BY ds.DASId,ds.DASCode, emp.Name, pr.CreatedOn, lt.RecentDataEntryDateTime, lt.RecentEmpId,  trans.EmpRole, ds.Honorarium, 
         ds.TitleofAccount,FQ.Vendorname, FQ.Amount,ds.UpdatedBy, ds.UpdatedOn,FQ.LastSavedBy, FQ.LastSavedOn;

END;
