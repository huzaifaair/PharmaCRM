IF OBJECT_ID('dbo.DD_SP_showAllApproved', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_showAllApproved
END
GO
--added by : Muhammad Shoaib on 24 July 2024
CREATE PROCEDURE DD_SP_showAllApproved
AS
BEGIN
	
		WITH LatestTransaction AS (
			SELECT 
				Code,
				MAX(DataEntryDateTime) AS LatestDataEntryDateTime,
				MAX(EmpId) AS RecentEmpId
			FROM DAS_DD_TransactionLogTAB
			GROUP BY Code
		),
		TransactionDetails AS (
			SELECT
				trans.Code,
				trans.DataEntryDateTime,
				trans.EmpId,
				trans.EmpRole
			FROM
				DAS_DD_TransactionLogTAB trans
			INNER JOIN
				LatestTransaction lt ON trans.Code = lt.Code AND trans.DataEntryDateTime = lt.LatestDataEntryDateTime
		)
		SELECT 
			ds.DASId,ds.DASCode, emp.Name AS CreatedBy,ds.CreatedOn, td.DataEntryDateTime, ( select Name from vEmployeeAll Where EmpId = td.EmpId) AS FinalApprovalBy,td.EmpRole,ds.Honorarium, ds.TitleofAccount,
			vn.Vendorname, vn.Amount,( select Name from vEmployeeAll Where EmpId = ds.UpdatedBy) as checquedUpdatedBy, ds.UpdatedOn as checquedUpdatedOn, vn.LastSavedBy, vn.LastSavedOn,
			 (SELECT Amount FROM DAS_DD_DASVendorQuotation WHERE DASId = ds.DASId AND IsRecommended = 1) AS RecommendedAmount
		FROM DAS_DD_DASProject ds
		LEFT JOIN DAS_DD_DASVendorQuotation vn ON ds.DASId = vn.DASId 
		LEFT JOIN DAS_DD_Project pr ON pr.ProjectId = ds.ProjectId
		LEFT JOIN vEmployeeAll emp ON ds.CreatedBy = emp.EmpId
		LEFT JOIN TransactionDetails td ON ds.DASId = td.Code
		WHERE ds.ProjectStatusId != 1
		ORDER BY ds.DASId DESC;


END