IF OBJECT_ID('dbo.Get_UserWiseDAS_SP_ForWEB', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Get_UserWiseDAS_SP_ForWEB
END
GO

CREATE PROCEDURE Get_UserWiseDAS_SP_ForWEB
@EmpId int
AS 
BEGIN
	SELECT 
	ddp.DasId, 
	ddp.DASCode, 
	ddp.ProjectId, 
	prj.CreatedOn,
	ddp.ProjectStatusId AS ApprovalStatus,
	pp.ProductId,
	prj.UserRole AS CreatedRole,
	vEmployeeAll.Name as CreatedBy,
	tmn.TerritoryName AS Territory,
	prj.TeamName AS Team,
	vEmployeeAll.Active as CreaterEmployeeStatus,
	prj.CustomerCode AS DoctorId,
	prj.CustomerName AS Doctor,
	prj.CustomerCity AS City,
	ddp.AcademicSpeciality AS AcademicService,
	ddp.Honorarium,
	ddp.NoofMonths AS NoOfInstallement,
	ddp.MonthlyInstallments,
	prj.ProjectDuration AS DASDuration,
	prod.Product AS Product,
	lastEmp.Name as LastApprovedBy ,
	trans.DataEntryDateTime as LastApprovedOn,
	(SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = ddp.ProjectId) AS SalesTarget,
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
WHERE prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)

AND trans.EmpId = @EmpId AND trans.FormId = 2 AND ddp.ProjectStatusId IN (3,8,9,10,11,12,13)


END
GO