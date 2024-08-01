IF OBJECT_ID('dbo.Get_DAS_SP_ForWEB', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Get_DAS_SP_ForWEB
END
GO
--added by : Muhammad Areeb on 24 April 2024
CREATE PROCEDURE Get_DAS_SP_ForWEB
@enDasFilter int = 0,
@statusId int
AS
	BEGIN
		IF @enDasFilter = 1
		BEGIN
			WITH CTE_ProjProduct AS (
				SELECT ProjectId, MAX(ProductId) AS ProductId, SUM(SalesLastSixMonthsValue) AS SalesLastSixMonthsValue
				FROM DAS_DD_ProjProduct GROUP BY ProjectId
			),
			CTE_ProjMedical AS (
				SELECT ProjectId, MAX(SalesShare) AS SalesShare
				FROM DAS_DD_ProjMedical GROUP BY ProjectId
			)
			SELECT ddp.DasId, ddp.ProjectId, prj.RequestCreatedOn AS CreatedOn, ddp.ProjectStatusId AS ApprovalStatus,pp.ProductId, 
			pp.SalesLastSixMonthsValue,
			prj.UserRole AS CreatedRole, vEmployeeAll.Name AS CreatedBy,tmn.TerritoryName AS Territory,prj.TeamName AS Team,vEmployeeAll.Active AS CreaterEmployeeStatus,
			prj.CustomerName AS Doctor,prj.CustomerCity AS City, ddp.AcademicSpeciality AS AcademicService, ddp.Honorarium, ddp.NoofMonths AS NoOfInstallement,
			ddp.MonthlyInstallments,    ddp.DsDuration AS DASDuration,    prod.Product AS Product,    med.SalesShare AS TeamShare,    lastEmp.Name AS LastApprovedBy,
			trans.DataEntryDateTime AS LastApprovedOn, ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM  DAS_DD_DASProject ddp
			INNER JOIN DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN CTE_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN vEmployeeAll ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN CTE_ProjMedical med ON prj.ProjectId = med.ProjectId 
			WHERE 
			prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) 
			AND trans.DataEntryDateTime = (SELECT MAX(DataEntryDateTime) FROM DAS_DD_TransactionLogTAB WHERE Code = trans.Code)
			AND ddp.ProjectStatusId = @statusId
		END
		ELSE IF @enDasFilter = 2
		BEGIN
		WITH AggregatedMedical AS (
				SELECT 
				ProjectId,
				MAX(SalesShare) AS TeamShare
			FROM DAS_DD_ProjMedical
			GROUP BY ProjectId
			),
			AggregatedProducts AS (
				SELECT 
					pp.ProjectId,
					MAX(prod.ProductID) AS ProductId,
					MAX(prod.Product) AS ProductName, -- Adjust columns as necessary
					MAX(pp.SalesLastSixMonthsValue) AS SalesLastSixMonthsValue -- Assuming you want the maximum value
				FROM DAS_DD_ProjProduct pp
				INNER JOIN SS_Product_Setup prod ON pp.ProductId = prod.ProductID
				GROUP BY pp.ProjectId
			),
			FilteredProjects AS (
				SELECT FK_DAS_DD_ProjectId AS ProjectId
				FROM DAS_DD_ProjTeams 
				GROUP BY FK_DAS_DD_ProjectId 
				HAVING COUNT(DISTINCT FK_TeamId) = 1
			)
			SELECT DISTINCT
				das.DasId, das.ProjectId, prj.RequestCreatedOn AS CreatedOn, das.ProjectStatusId AS ApprovalStatus, prj.UserRole AS CreatedRole, emp.Name AS CreatedBy,
				prj.CustomerName AS Doctor,prj.CustomerCity AS City, das.AcademicSpeciality AS AcademicService, ter.TerritoryName AS Territory, 
				t.Name AS Team,emp.Active AS CreaterEmployeeStatus,emp.Name AS LastApprovedBy, das.Honorarium, das.NoofMonths AS NoOfInstallement,
				das.MonthlyInstallments,das.DsDuration AS DASDuration,
				(SELECT MAX(trans.DataEntryDateTime) 
				 FROM DAS_DD_TransactionLogTAB trans 
				 WHERE das.DASId = trans.Code) AS LastApprovedOn,
				med.TeamShare, prod.ProductId, prod.ProductName,prod.SalesLastSixMonthsValue,das.*, prj.*, ter.*, t.*, emp.*
				FROM DAS_DD_DASProject das
				INNER JOIN DAS_DD_Project prj ON das.ProjectId = prj.ProjectId
				INNER JOIN vEmployeeAll emp ON das.CreatedBy = emp.EmpId
				INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
				INNER JOIN SS_Team t ON das.TeamId = t.TeamId
				INNER JOIN AggregatedMedical med ON prj.ProjectId = med.ProjectId
				INNER JOIN AggregatedProducts prod ON prj.ProjectId = prod.ProjectId
				INNER JOIN FilteredProjects fp ON prj.ProjectId = fp.ProjectId
				ORDER BY das.DASId DESC;
		END
		ELSE
		BEGIN
			WITH AggregatedMedical AS (
				SELECT 
				ProjectId,
				MAX(SalesShare) AS TeamShare
			FROM DAS_DD_ProjMedical
			GROUP BY ProjectId
			),
			AggregatedProducts AS (
				SELECT 
					pp.ProjectId,
					MAX(prod.ProductID) AS ProductId,
					MAX(prod.Product) AS ProductName, -- Adjust columns as necessary
					MAX(pp.SalesLastSixMonthsValue) AS SalesLastSixMonthsValue -- Assuming you want the maximum value
				FROM DAS_DD_ProjProduct pp
				INNER JOIN SS_Product_Setup prod ON pp.ProductId = prod.ProductID
				GROUP BY pp.ProjectId
			),
			FilteredProjects AS (
				SELECT FK_DAS_DD_ProjectId AS ProjectId
				FROM DAS_DD_ProjTeams 
				GROUP BY FK_DAS_DD_ProjectId 
				HAVING COUNT(DISTINCT FK_TeamId) > 1
			)
			SELECT DISTINCT
				das.DasId, das.ProjectId, prj.RequestCreatedOn AS CreatedOn, das.ProjectStatusId AS ApprovalStatus, prj.UserRole AS CreatedRole, emp.Name AS CreatedBy,
				prj.CustomerName AS Doctor,prj.CustomerCity AS City, das.AcademicSpeciality AS AcademicService, ter.TerritoryName AS Territory, 
				t.Name AS Team,emp.Active AS CreaterEmployeeStatus,emp.Name AS LastApprovedBy, das.Honorarium, das.NoofMonths AS NoOfInstallement,
				das.MonthlyInstallments,das.DsDuration AS DASDuration,
				(SELECT MAX(trans.DataEntryDateTime) 
				 FROM DAS_DD_TransactionLogTAB trans 
				 WHERE das.DASId = trans.Code) AS LastApprovedOn,
				med.TeamShare, prod.ProductId, prod.ProductName,prod.SalesLastSixMonthsValue,das.*, prj.*, ter.*, t.*, emp.*
				FROM DAS_DD_DASProject das
				INNER JOIN DAS_DD_Project prj ON das.ProjectId = prj.ProjectId
				INNER JOIN vEmployeeAll emp ON das.CreatedBy = emp.EmpId
				INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
				INNER JOIN SS_Team t ON das.TeamId = t.TeamId
				INNER JOIN AggregatedMedical med ON prj.ProjectId = med.ProjectId
				INNER JOIN AggregatedProducts prod ON prj.ProjectId = prod.ProjectId
				INNER JOIN FilteredProjects fp ON prj.ProjectId = fp.ProjectId
				ORDER BY das.DASId DESC;
		END	
	END
GO

