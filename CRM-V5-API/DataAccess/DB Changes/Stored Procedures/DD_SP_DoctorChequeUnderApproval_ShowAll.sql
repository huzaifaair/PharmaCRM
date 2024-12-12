
IF OBJECT_ID('dbo.DD_SP_DoctorChequeUnderApproval_ShowAll', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorChequeUnderApproval_ShowAll
END
GO

CREATE PROCEDURE DD_SP_DoctorChequeUnderApproval_ShowAll
@TeamId nvarchar(max) = null
AS
BEGIN

	  WITH LatestTransaction AS (
	  SELECT trans.Code AS DASId, MAX(trans.DataEntryDateTime) AS RecentDataEntryDateTime,
	   MAX(trans.EmpId) AS RecentEmpId
	  FROM DAS_DD_TransactionLogTAB trans 
	  GROUP BY trans.Code
  )
SELECT P.DASId, P.DASCode, emp.Name AS CreatedBy, ISNULL(DP.RequestCreatedOn,P.CreatedOn) AS CreatedOn,
CASE 
        WHEN (SELECT Name FROM vEmployeeAll WHERE EmpId = lt.RecentEmpId) = emp.Name THEN NULL
        ELSE lt.RecentDataEntryDateTime
    END AS DataEntryDateTime,
 CASE 
        WHEN (SELECT Name FROM vEmployeeAll WHERE EmpId = lt.RecentEmpId) = emp.Name THEN NULL
        ELSE (SELECT Name FROM vEmployeeAll WHERE EmpId = lt.RecentEmpId)
    END AS FinalApprovalBy, 
 CASE 
        WHEN (SELECT Name FROM vEmployeeAll WHERE EmpId = lt.RecentEmpId) = emp.Name THEN NULL
        ELSE trans.EmpRole
 END AS EmpRole ,
 P.Honorarium, P.TitleofAccount, V.Amount, V.Vendorname, V.LastSavedBy, V.LastSavedOn,
 (select Name from vEmployeeAll Where EmpId = P.UpdatedBy) as checquedUpdatedBy, P.UpdatedOn as checquedUpdatedOn
 FROM DAS_DD_DASProject P
 LEFT JOIN DAS_DD_Project DP ON DP.ProjectId = P.ProjectId
 JOIN LatestTransaction lt ON P.DASId = lt.DASId
 LEFT JOIN DAS_DD_DASVendorQuotation V ON V.DASId = P.DASId AND IsRecommended = 1
 LEFT JOIN vEmployeeAll emp ON DP.CreatedBy = emp.EmpId
 LEFT JOIN DAS_DD_TransactionLogTAB trans ON P.DASId = trans.Code AND trans.DataEntryDateTime = lt.RecentDataEntryDateTime
 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
 INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
 WHERE P.ProjectStatusId != 3 AND trans.DataEntryDateTime IS NOT NULL AND (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
 GROUP BY P.DASId, P.DASCode, emp.Name,DP.RequestCreatedOn, P.CreatedOn,lt.RecentDataEntryDateTime, lt.RecentEmpId,  trans.EmpRole, P.Honorarium, 
     P.TitleofAccount,  V.Amount, V.Vendorname, V.LastSavedBy, V.LastSavedOn,P.UpdatedBy, P.UpdatedOn;
END
GO
