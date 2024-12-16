IF OBJECT_ID('dbo.DD_SP_ShowAllRequestedAccTitle', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_ShowAllRequestedAccTitle
END
GO
--added by : Muhammad Shoaib on 24 July 2024
CREATE PROCEDURE DD_SP_ShowAllRequestedAccTitle
@TeamId nvarchar(max) = null
AS
BEGIN
		WITH LatestTransaction AS (
	SELECT 
		Code,
		MAX(DataEntryDateTime) AS LatestDataEntryDateTime,
		MAX(EmpId) AS RecentEmpId
	FROM DAS_DD_TransactionLogTAB Where Status IN(1, 4,5,6,3)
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
),
	FilteredVendorQuotation AS (
		SELECT V.*, 
			   ROW_NUMBER() OVER (PARTITION BY V.DASId ORDER BY V.Amount ASC) AS RowNum
		FROM DAS_DD_DASVendorQuotation V
		WHERE V.IsRecommended = 0
	)
SELECT 
	ds.DASId,ds.DASCode, emp.Name AS CreatedBy,pr.CreatedOn, td.DataEntryDateTime, ( select Name from vEmployeeAll Where EmpId = td.EmpId) AS FinalApprovalBy,td.EmpRole,ds.Honorarium, ds.TitleofAccount,
	FQ.Vendorname, FQ.Amount,( select Name from vEmployeeAll Where EmpId = ds.UpdatedBy) as checquedUpdatedBy, ds.UpdatedOn as checquedUpdatedOn, FQ.LastSavedBy, FQ.LastSavedOn,
	 (SELECT Amount FROM DAS_DD_DASVendorQuotation WHERE DASId = ds.DASId AND IsRecommended = 1) AS RecommendedAmount
FROM DAS_DD_DASProject ds
LEFT JOIN DAS_DD_Project pr ON pr.ProjectId = ds.ProjectId
LEFT JOIN vEmployeeAll emp ON pr.CreatedBy = emp.EmpId
LEFT JOIN FilteredVendorQuotation FQ ON ds.DASId = FQ.DASId AND FQ.RowNum = 1 
LEFT JOIN TransactionDetails td ON ds.DASId = td.Code
 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = ds.TerritoryId
 INNER JOIN SS_Team as team ON ds.TeamId = team.TeamId
WHERE ds.ProjectStatusId != 1 AND 
td.DataEntryDateTime IS NOT NULL AND IsRequestChangeTitleAcc = 1 AND (@TeamId IS NULL OR ds.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
Group By ds.DASId,ds.DASCode, emp.Name,pr.CreatedOn, td.DataEntryDateTime,td.EmpRole,ds.Honorarium, ds.TitleofAccount,FQ.Vendorname, FQ.Amount,
 ds.UpdatedOn, FQ.LastSavedBy, FQ.LastSavedOn,td.EmpId, ds.UpdatedBy
ORDER BY ds.DASId DESC;


END