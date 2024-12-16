IF OBJECT_ID('dbo.Get_DD_PendingDASCount', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Get_DD_PendingDASCount
END
GO

CREATE PROCEDURE Get_DD_PendingDASCount
@statusId int,
@TeamId nvarchar(max) = null
AS
BEGIN
	WITH CTE_ProjProduct AS (
					SELECT ProjectId, MAX(ProductId) AS ProductId, SUM(SalesLastSixMonthsValue) AS SalesLastSixMonthsValue
					FROM DAS_DD_ProjProduct GROUP BY ProjectId
				),
				CTE_ProjMedical AS (
					SELECT ProjectId, MAX(SalesShare) AS SalesShare
					FROM DAS_DD_ProjMedical GROUP BY ProjectId
				)
				SELECT Count(ddp.DasId) as DASPendingCount
				FROM  DAS_DD_DASProject ddp
				INNER JOIN DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
				INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
				INNER JOIN CTE_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
				INNER JOIN vEmployeeAll ON vEmployeeAll.EmpId = prj.CreatedBy
				INNER JOIN SS_Team as team ON ddp.TeamId = team.TeamId
				INNER JOIN SS_Product_Setup prod ON pp.ProductId = prod.ProductID
				INNER JOIN DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
				INNER JOIN vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
				INNER JOIN CTE_ProjMedical med ON prj.ProjectId = med.ProjectId 
				WHERE 
				prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) 
				AND trans.DataEntryDateTime = (SELECT MAX(DataEntryDateTime) FROM DAS_DD_TransactionLogTAB WHERE Code = trans.Code)
				AND ddp.ProjectStatusId = @statusId
				AND (@TeamId IS NULL OR ddp.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
END