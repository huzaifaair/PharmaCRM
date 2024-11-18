IF OBJECT_ID('dbo.fn_getApprovalHierarchyForDas', 'A') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP FUNCTION dbo.fn_getApprovalHierarchyForDas
END
GO


CREATE FUNCTION [dbo].[fn_getApprovalHierarchyForDas]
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
    DECLARE @json NVARCHAR(MAX);
    DECLARE @PORjson NVARCHAR(MAX);
	SET @SNo = @SNo + 1;
	SELECT @json = Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 3; --consent form policy
	SELECT @PORjson = Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 5; --consent form policy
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
	ELSE IF(@Param_WorkFlowCode IN (1003) )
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
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON  _emp.dsgId = roleMap.DsgIds  OR _emp.EmpId = roleMap.EmpId
		Where PT.FK_DAS_DD_ProjectId = @Param_ParentRecordID --AND roleMap.Role IN ('SM', 'DSM')
	END
	ELSE IF(@Param_WorkFlowCode IN (1004) )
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
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON  _emp.dsgId = roleMap.DsgIds  OR _emp.EmpId = roleMap.EmpId
		Where PT.FK_DAS_DD_ProjectId = @Param_ParentRecordID --AND roleMap.Role IN ('PM','DSM','Team Head', 'Team Director')
	END
	ELSE IF(@Param_WorkFlowCode IN (1005) )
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
		Where PT.FK_DAS_DD_ProjectId = @Param_ParentRecordID
	END
	ELSE IF(@Param_WorkFlowCode IN (1006) )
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
				 _emp.Active from TblEmployee as _emp
		Where _emp.EmpId = @EmpId;
	END
	ELSE IF(@Param_WorkFlowCode IN (1007) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role NOT IN ('SPO')
	END
	ELSE IF(@Param_WorkFlowCode IN (1008) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN ('SM','DSM')
	END
	ELSE IF(@Param_WorkFlowCode IN (1009) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN ('PM','BUH', 'Team Head', 'Team Director')
	END
	ELSE IF(@Param_WorkFlowCode IN (1010) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN ('SM','DSM')
	END
	ELSE IF(@Param_WorkFlowCode IN (1011) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN ('SM','DSM', 'PM','BUH', 'Team Head', 'Team Director')
	END
	ELSE IF(@Param_WorkFlowCode IN (1012) )
	BEGIN
		WITH StatusHistory AS (
		SELECT Status, DataEntryDateTime, ROW_NUMBER() OVER (ORDER BY DataEntryDateTime DESC) AS RowNum
		FROM DAS_DD_TransactionLogTAB Where Code = @Param_ParentRecordID and FormId = 2
				),

				LastRole AS (SELECT top 1  CASE Status
						WHEN 1 THEN 'DSM'
						WHEN 3 THEN 'SM'
						WHEN 4 THEN 'PM'
						WHEN 5 THEN 'BUH'
						WHEN 6 THEN 'Team Head'
						WHEN 7 THEN 'Team Director'
						ELSE ''  -- Fallback for any unmatched status
					END AS StatusDescription
				FROM StatusHistory
				WHERE Status != 14 AND DataEntryDateTime < (SELECT DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Status = 14 
										  ORDER BY DataEntryDateTime DESC OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY)
				ORDER BY DataEntryDateTime DESC
				)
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role = (SELECT StatusDescription FROM LastRole);
	END
	ELSE IF(@Param_WorkFlowCode IN (1016) )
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
				 _emp.Active FROM TblEmployee AS _emp
				WHERE _emp.EmpId = @EmpId
	END
	ELSE IF(@Param_WorkFlowCode IN (1027) )
	BEGIN
		DECLARE @Honorarium INT = NULL;
		DECLARE @ResponsiblePersonRole nvarchar(MAX) = NULL;
		SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 5; --POR policy
		Select @Honorarium = Honorarium from DAS_DD_DASProject Where DASId = @Param_ParentRecordID
		IF(@Honorarium > (JSON_VALUE(@json, '$.Amount')))
		BEGIN
		 select @ResponsiblePersonRole = (JSON_VALUE(@json, '$.ResponsiblePerson1'))
		END
		ELSE
		BEGIN
		 select @ResponsiblePersonRole = (JSON_VALUE(@json, '$.ResponsiblePerson2'))
		END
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role = (@ResponsiblePersonRole);
	END
	ELSE IF(@Param_WorkFlowCode IN (1018,1023) )
	BEGIN
	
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
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND _emp.Active <> 0;
	END
	ELSE IF(@Param_WorkFlowCode IN (1019) )
	BEGIN
	DECLARE @ConsentFormAndPORRole nvarchar(MAX) = NULL;
	SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --EmailIntemation policy
	 select @ConsentFormAndPORRole = (JSON_VALUE(@json, '$.ConsentFormAndPOR.ConsentPORUploadIntimation'))
	 IF CHARINDEX('Product Manager', @ConsentFormAndPORRole) > 0
		BEGIN
			SET @ConsentFormAndPORRole = REPLACE(@ConsentFormAndPORRole, 'Product Manager', 'PM');
		END
		-- Create a temporary table to hold the split roles
		DECLARE @RoleTable TABLE (Role NVARCHAR(MAX));

		-- Split the roles and insert them into the temporary table
		INSERT INTO @RoleTable (Role)
		SELECT TRIM(tuple) FROM DD_Fn_split_string(@ConsentFormAndPORRole, ',');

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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN (SELECT Role FROM @RoleTable); 
	END
	ELSE IF(@Param_WorkFlowCode IN (1020) )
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
				 _emp.Active FROM TblEmployee AS _emp
				WHERE _emp.EmpId = @EmpId
	END
	ELSE IF(@Param_WorkFlowCode IN (1021) )
	BEGIN

	SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --EmailIntemation policy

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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN (JSON_VALUE(@json, '$.ConsentFormAndPOR.DoctorRefused'))

	END
	ELSE IF(@Param_WorkFlowCode IN (1022) )
	BEGIN

	SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 3; --Consent form policy

	 INSERT INTO @AllHeads (SNo, ReportTo, DesigId, EmpName, EmpId, MainDepartment, Department, EmpCode, Designation, Active)
	 SELECT TOP 1 _emp.EmpId, 
				_emp.ReportTo, 
				_emp.dsgId, 
				_emp.FirstName, 
				_emp.EmpId, 
				'' AS MainDepartment, 
				'' AS Department, 
				_emp.EmpCode, 
				'' AS Designation, 
				 _emp.Active FROM TblEmployee AS _emp
				WHERE _emp.Email = JSON_VALUE(@json, '$.ChangeTitleOfAccountEmail')

	END
	ELSE IF(@Param_WorkFlowCode IN (1024) )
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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN (JSON_VALUE(@json, '$.Role'))
	END
	ELSE IF(@Param_WorkFlowCode IN (1025) )
	BEGIN
	 SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --EmailIntemation policy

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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN (JSON_VALUE(@json, '$.ConsentFormAndPOR.DoctorRefused'))
	END
	ELSE IF(@Param_WorkFlowCode IN (1026) )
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
				 _emp.Active FROM TblEmployee AS _emp
				WHERE _emp.EmpId = @EmpId
	END
	ELSE IF(@Param_WorkFlowCode IN (1017) )
	BEGIN
		WITH TopRecord AS (
			SELECT TOP 1 Status FROM DAS_DD_TransactionLogTAB WHERE Code = @Param_ParentRecordID AND FormId = 2
			ORDER BY DataEntryDateTime DESC
		),
		RoleMapping AS (
		SELECT top 1
			CASE 
				WHEN (SELECT Status FROM TopRecord) = 1 THEN 'DSM'
				WHEN (SELECT Status FROM TopRecord) = 2 THEN 'SM'
				WHEN (SELECT Status FROM TopRecord) = 4 THEN 'PM'
				WHEN (SELECT Status FROM TopRecord) = 5 THEN 'BUH'
				WHEN (SELECT Status FROM TopRecord) = 6 THEN 'Team Head'
				WHEN (SELECT Status FROM TopRecord) = 7 THEN 'Team Director'
				ELSE NULL
			END AS Role
		FROM DAS_DD_TransactionLogTAB
		WHERE Code = @Param_ParentRecordID AND FormId = 2 AND (SELECT Status FROM TopRecord) != 3 ORDER BY DataEntryDateTime DESC )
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
						 _emp.Active FROM TblEmployee AS _emp
						INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
						INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
						WHERE T.TeamId = @TeamID AND  roleMap.Role = (SELECT Role FROM RoleMapping)
	 
	END
	ELSE IF(@Param_WorkFlowCode IN (1028) )
	BEGIN
	 SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 7; --EmailIntemation policy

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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE T.TeamId = @TeamID AND roleMap.Role IN (JSON_VALUE(@json, '$.Role'))
	END
	ELSE IF(@Param_WorkFlowCode IN (1029) )
	BEGIN
		DECLARE @ConsentFormAndPORRole_ nvarchar(MAX) = NULL;
		 SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --EmailIntemation policy

		select @ConsentFormAndPORRole_ = (JSON_VALUE(@json, '$.UnderperformingReviews'))
		IF CHARINDEX('Product Manager', @ConsentFormAndPORRole_) > 0
		BEGIN
			SET @ConsentFormAndPORRole_ = REPLACE(@ConsentFormAndPORRole_, 'Product Manager', 'PM');
		END

		DECLARE @RoleTable_ TABLE (Role NVARCHAR(MAX));

		-- Split the roles and insert them into the temporary table
		INSERT INTO @RoleTable_ (Role)
		SELECT TRIM(tuple) FROM DD_Fn_split_string(@ConsentFormAndPORRole_, ',');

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
			 _emp.Active FROM TblEmployee AS _emp
			INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
			INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
			WHERE T.TeamId = @TeamID AND roleMap.Role IN (SELECT Role FROM @RoleTable_)
	END
	ELSE IF(@Param_WorkFlowCode IN (1030) )
	BEGIN
		DECLARE @role NVARCHAR(50);
		DECLARE @recipientEmail NVARCHAR(100);
		SELECT  @json =  Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --EmailIntemation policy

		SET @role = JSON_VALUE(@json, '$.DASVerificationSummary.Role');
		SET @recipientEmail = JSON_VALUE(@json, '$.DASVerificationSummary.Email');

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
				 _emp.Active FROM TblEmployee AS _emp
				INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
				INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
				WHERE  _emp.Email IN (@recipientEmail) OR roleMap.Role IN (@role)
	END
	ELSE IF(@Param_WorkFlowCode IN (1031) )
	BEGIN
		DECLARE @EmailIntimationPolicy NVARCHAR(MAX),
		@IsAllowedToSendOnClose BIT,@EmployeeCode NVARCHAR(MAX) ;

		SELECT @EmailIntimationPolicy = Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --email intimation policy
		SELECT @IsAllowedToSendOnClose = (JSON_VALUE(@EmailIntimationPolicy, '$."ProjectAndDAS"."IsClosed"'))
		DECLARE @EmpCodes TABLE (EmployeeCode NVARCHAR(50));
		INSERT INTO @EmpCodes (EmployeeCode)
		SELECT EmployeeCode FROM dbo.fn_GetAuthoritieswiseEmpCode();
		
		IF(@IsAllowedToSendOnClose = 1)
		BEGIN
			-- First part: Records where EmpCode is in #EmployeeCodes
			INSERT INTO @AllHeads
			SELECT _emp.EmpId as SNo, 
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
			WHERE EmpCode IN (SELECT EmployeeCode FROM @EmpCodes)
			UNION
			SELECT _emp.EmpId as SNo, 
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
			INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.dsgId = roleMap.DsgIds
			INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
			WHERE roleMap.Role IN (SELECT Role FROM GetApprovalAuthoritiesRole_DD(9))
			  AND T.TeamId = @TeamID;

		END
	END
    RETURN;
END
GO