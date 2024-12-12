IF OBJECT_ID('dbo.Get_DAS_SP_ForWEB', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Get_DAS_SP_ForWEB
END
GO
--added by : Muhammad Areeb on 24 April 2024
CREATE PROCEDURE Get_DAS_SP_ForWEB
@enDasFilter int = 0,
@statusId int,
@UserRole nvarchar(max),
@TeamId nvarchar(max) = null
AS
	BEGIN
		Declare @ApprovalUserName nvarchar(500)= (Select top(1) Name From vEmployeeAll Where Designation = @UserRole);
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
			SELECT ddp.DasId, ddp.ProjectId, prj.RequestCreatedOn AS CreatedOn, ddp.ProjectStatusId AS ApprovalStatus ,  @ApprovalUserName as ApprovalUserName ,pp.ProductId, 
			pp.SalesLastSixMonthsValue,
			prj.UserRole AS CreatedRole, vEmployeeAll.Name AS CreatedBy,tmn.TerritoryName AS Territory,(Select Name from SS_Team Where TeamId =  prj.TeamId) AS Team,vEmployeeAll.Active AS CreaterEmployeeStatus,
			prj.CustomerCode AS CustomerCode,prj.CustomerName AS Doctor,prj.CustomerCity AS City, ddp.AcademicSpeciality AS AcademicService, ddp.Honorarium, ddp.NoofMonths AS NoOfInstallement,
			ddp.MonthlyInstallments,    ddp.DsDuration AS DASDuration, prod.Product AS Product,  
			med.SalesShare AS TeamShare,  lastEmp.Name AS LastApprovedBy,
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
			INNER JOIN SS_Team as team ON ddp.TeamId = team.TeamId
			WHERE trans.DataEntryDateTime = (SELECT MAX(DataEntryDateTime) FROM DAS_DD_TransactionLogTAB WHERE Code = trans.Code)
			AND ddp.ProjectStatusId = @statusId AND (@TeamId IS NOT NULL OR ddp.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
			Group by ddp.DasId, ddp.ProjectId, prj.RequestCreatedOn, ddp.ProjectStatusId ,pp.ProductId,pp.SalesLastSixMonthsValue,prj.UserRole, vEmployeeAll.Name ,tmn.TerritoryName,
			prj.TeamId,vEmployeeAll.Active,prj.CustomerName ,prj.CustomerCode ,prj.CustomerCity, ddp.AcademicSpeciality, ddp.Honorarium, ddp.NoofMonths,
			ddp.MonthlyInstallments, ddp.DsDuration,  prod.Product ,med.SalesShare,  lastEmp.Name,trans.DataEntryDateTime,ddp.CreatedOn
		END
		ELSE IF @enDasFilter = 2
		BEGIN
			WITH AggregatedMedical AS (
			SELECT ProjectId, MAX(SalesShare) AS TeamShare 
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
			)
			SELECT das.DASId, das.ProjectId, prj.RequestCreatedOn AS CreatedOn, das.ProjectStatusId AS ApprovalStatus , @ApprovalUserName as ApprovalUserName,  prj.UserRole AS CreatedRole, emp.Name AS CreatedBy,
				prj.CustomerCode AS CustomerCode,prj.CustomerName AS Doctor, prj.CustomerCity AS City, das.AcademicSpeciality AS AcademicService, ter.TerritoryName AS Territory, 
				t.Name AS Team, emp.Active AS CreaterEmployeeStatus, emp.Name AS LastApprovedBy, das.Honorarium, das.NoofMonths AS NoOfInstallement,
				das.MonthlyInstallments, das.DsDuration AS DASDuration,
				(SELECT MAX(trans.DataEntryDateTime) 
				 FROM DAS_DD_TransactionLogTAB trans 
				 WHERE das.DASId = trans.Code) AS LastApprovedOn,
				ISNULL(med.TeamShare, 0) AS TeamShare, 
				ISNULL(prod.ProductId, NULL) AS ProductId, 
				ISNULL(prod.ProductName, '') AS ProductName,
				ISNULL(prod.SalesLastSixMonthsValue, 0) AS SalesLastSixMonthsValue,
				das.*, prj.*, ter.*, t.*, emp.*
			FROM DAS_DD_DASProject das
			LEFT JOIN DAS_DD_Project prj ON das.ProjectId = prj.ProjectId
			LEFT JOIN vEmployeeAll emp ON das.CreatedBy = emp.EmpId
			LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
			LEFT JOIN AggregatedMedical med ON prj.ProjectId = med.ProjectId
			LEFT JOIN AggregatedProducts prod ON prj.ProjectId = prod.ProjectId
			WHERE (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = prj.ProjectId) = 0
			 AND (@TeamId IS NOT NULL OR das.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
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
				HAVING COUNT(DISTINCT FK_TeamId) >= 1
			)
			SELECT DISTINCT
				das.DasId, das.ProjectId, prj.RequestCreatedOn AS CreatedOn, das.ProjectStatusId AS ApprovalStatus , @ApprovalUserName as ApprovalUserName , prj.UserRole AS CreatedRole, emp.Name AS CreatedBy,
				prj.CustomerCode AS CustomerCode, prj.CustomerName AS Doctor,prj.CustomerCity AS City, das.AcademicSpeciality AS AcademicService, ter.TerritoryName AS Territory, 
				t.Name AS Team,emp.Active AS CreaterEmployeeStatus,emp.Name AS LastApprovedBy, das.Honorarium, das.NoofMonths AS NoOfInstallement,
				das.MonthlyInstallments,das.DsDuration AS DASDuration,
				(SELECT MAX(trans.DataEntryDateTime) 
				 FROM DAS_DD_TransactionLogTAB trans 
				 WHERE das.DASId = trans.Code) AS LastApprovedOn,
				med.TeamShare, prod.ProductId, prod.ProductName,prod.SalesLastSixMonthsValue,das.*, prj.*, ter.*, t.*, emp.*
				FROM DAS_DD_DASProject das
				LEFT JOIN DAS_DD_Project prj ON das.ProjectId = prj.ProjectId
				LEFT JOIN vEmployeeAll emp ON das.CreatedBy = emp.EmpId
				LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
				LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
				LEFT JOIN AggregatedMedical med ON prj.ProjectId = med.ProjectId
				LEFT JOIN AggregatedProducts prod ON prj.ProjectId = prod.ProjectId
				LEFT JOIN FilteredProjects fp ON prj.ProjectId = fp.ProjectId
				Where  (@TeamId IS NOT NULL OR das.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
				ORDER BY das.DASId DESC;
		END	
	END
GO

