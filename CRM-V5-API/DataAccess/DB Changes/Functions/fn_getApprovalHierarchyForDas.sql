
Create FUNCTION [dbo].[fn_getApprovalHierarchyForDas]
(
    @EmpId int, 
	@GetActiveEmployeesOnly bit, 
    @Param_LoginCulture nvarchar(max), 
    @Param_LoginCompanyId int, 
    @Param_WorkFlowCode int = 0,
	@Param_MaxReportToLevels int = 0,
    @TeamID int = 0,
	@Param_ParentRecordID INT = 0
)
RETURNS @AllHeads TABLE (
    SNo int NULL,
    ReportTo int NULL,
    DesigId int NULL,
    EmpName nvarchar(150) NULL,
    EmpId int NULL,
    MainDepartment nvarchar(max) NULL,
    Department nvarchar(max) NULL,
    EmpCode nvarchar(10) NULL,
    Designation nvarchar(max) NULL,
    Active bit NULL
)
AS
BEGIN
	DECLARE @LoopBroken CHAR(1) = 'N', @_ReportTo INT = 0, @SNo INT = 0;
    SET @SNo = @SNo + 1;

	-- Fetch roles using the table-valued function
    DECLARE @roles TABLE (Role NVARCHAR(50));
    INSERT INTO @roles
    SELECT Role FROM dbo.GetApprovalAuthoritiesRole_DD(9);
	IF(@Param_WorkFlowCode IN (1001,1002) )
	BEGIN
	IF EXISTS (SELECT 1 FROM @roles WHERE Role IN ('DSM', 'SM'))
	BEGIN
		-- 'DSM or SM role exists in @roles.';
		     -- Insert data into @AllHeads by joining vEmployeeAll with SS_RoleDesignationMapping and filtering by roles
		INSERT INTO @AllHeads (SNo, ReportTo, DesigId, EmpName, EmpId, MainDepartment, Department, EmpCode, Designation, Active)
    
		   SELECT 
				_emp.EmpId, 
				_emp.ReportTo, 
				_emp.dsgId, 
				_emp.FirstName, 
				_emp.EmpId, 
				'' AS MainDepartment, 
				'' AS Department, 
				_emp.EmpCode, 
				'' AS Designation, 
				 _emp.Active
			FROM TblEmployee AS _emp
			INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
			INNER JOIN @roles AS r ON roleMap.Role = r.Role
			INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
			WHERE T.TeamId = @TeamID and  _emp.Active <> 0;
	END
	END
	IF(@Param_WorkFlowCode IN (1003) )
	BEGIN
	 INSERT INTO @AllHeads (SNo, ReportTo, DesigId, EmpName, EmpId, MainDepartment, Department, EmpCode, Designation, Active)
	 SELECT _emp.EmpId, 
				_emp.ReportTo, 
				_emp.dsgId, 
				_emp.FirstName, 
				_emp.EmpId, 
				'' AS MainDepartment, 
				'' AS Department, 
				_emp.EmpCode, 
				'' AS Designation, 
				 _emp.Active from DAS_DD_ProjTeams as PT
		INNER JOIN TblEmployee AS _emp ON _emp.EmpId = PT.EmployeeId
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON  _emp.dsgId = roleMap.DsgIds
		Where PT.FK_DAS_DD_ProjectId = @Param_ParentRecordID AND roleMap.Role IN ('SM', 'DSM')
	END
	IF(@Param_WorkFlowCode IN (1004) )
	BEGIN
	 INSERT INTO @AllHeads (SNo, ReportTo, DesigId, EmpName, EmpId, MainDepartment, Department, EmpCode, Designation, Active)
	 SELECT _emp.EmpId, 
				_emp.ReportTo, 
				_emp.dsgId, 
				_emp.FirstName, 
				_emp.EmpId, 
				'' AS MainDepartment, 
				'' AS Department, 
				_emp.EmpCode, 
				'' AS Designation, 
				 _emp.Active from DAS_DD_ProjTeams as PT
		INNER JOIN TblEmployee AS _emp ON _emp.EmpId = PT.EmployeeId
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON  _emp.dsgId = roleMap.DsgIds
		Where PT.FK_DAS_DD_ProjectId = @Param_ParentRecordID AND roleMap.Role IN ('Head Office')
	END


    RETURN;
END
