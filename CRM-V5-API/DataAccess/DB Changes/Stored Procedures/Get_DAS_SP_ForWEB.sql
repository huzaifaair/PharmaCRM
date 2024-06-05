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
			SELECT
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,				
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 				DAS_DD_DASProject ddp
			INNER JOIN 				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			
			Where prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
			AND ddp.ProjectStatusId = @statusId
		END
		ELSE IF @enDasFilter = 2
		BEGIN
			SELECT 
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 
				DAS_DD_DASProject ddp
			INNER JOIN 
				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 
				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 
				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 
				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 
				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 
				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 
				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN		
				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			WHERE 
				ddp.ProjectId IN (
					SELECT 
						FK_DAS_DD_ProjectId 
					FROM 
						DAS_DD_ProjTeams 
					GROUP BY 
						FK_DAS_DD_ProjectId 
					HAVING 
						COUNT(DISTINCT FK_TeamId) = 1
				) And  prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) 
				And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
		END
		ELSE
		BEGIN
			SELECT 
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 
				DAS_DD_DASProject ddp
			INNER JOIN 
				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 
				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 
				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 
				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 
				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 
				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 
				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			WHERE 
				ddp.ProjectId IN (
					SELECT 
						FK_DAS_DD_ProjectId 
					FROM 
						DAS_DD_ProjTeams 
					GROUP BY 
						FK_DAS_DD_ProjectId 
					HAVING 
						COUNT(DISTINCT FK_TeamId) > 1
				) And  prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup)
				And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
		END	
	END
GO

