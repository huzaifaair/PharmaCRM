IF OBJECT_ID('dbo.DD_SP_GetConcatenatedEmpIdsByWorkflowCodeFORCC', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetConcatenatedEmpIdsByWorkflowCodeFORCC
END
GO

CREATE PROCEDURE DD_SP_GetConcatenatedEmpIdsByWorkflowCodeFORCC
    @Param_WorkflowCode NVARCHAR(50),
	@Param_LoginEmpId INT,
	@Param_ToEmpId INT,
    @Param_ParentRecordID INT,
    @Param_CcEmpIds NVARCHAR(MAX) OUTPUT
AS
BEGIN
    DECLARE @TeamID INT;
	IF(cast(@Param_WorkFlowCode as int) in (1002,1004,1008,1009,1011,1012,1016,1017,1018, 1019,1020,1021,1022,1023,1024,1025,1026,1027,1028,1030))
	BEGIN
		SELECT @TeamID = a.TeamId FROM DAS_DD_Project a
		INNER JOIN DAS_DD_DASProject AS dp ON dp.ProjectId = a.ProjectId
		INNER JOIN tblTerritoryMasterNew AS TM ON TM.TerritoryId = a.TerritoryId
		WHERE dp.DASId= @Param_ParentRecordID;
	END
	ElSE IF(cast(@Param_WorkFlowCode as int) in (1001,1003,1005,1006,1007,1010))
	BEGIN 
		SELECT @TeamID = a.TeamId  FROM DAS_DD_Project a  WHERE a.ProjectId = @Param_ParentRecordID;
	END

	IF(cast(@Param_WorkFlowCode as int) = 1001 ) --1a
	BEGIN
    -- Return the result
		Print '@Param_LoginEmpId' + CAST(@Param_LoginEmpId as varchar)
		SET @Param_CcEmpIds = @Param_LoginEmpId;
		Print '@Param_CcEmpIds' + CAST(@Param_CcEmpIds as varchar)
		
		SELECT @Param_CcEmpIds = @Param_CcEmpIds + ', ' + ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE _emp.EmpId = @Param_ToEmpId
		Print '@Param_CcEmpIds' + CAST(@Param_CcEmpIds as varchar)
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN (1002,1004) )--1b  -1d
	BEGIN
		--creator
		Select @Param_CcEmpIds = ISNULL(P.CreatedBy,DP.CreatedBy) From DAS_DD_DASProject as DP
		INNER JOIN DAS_DD_Project as P ON P.ProjectId = DP.ProjectId
		Where DASId = @Param_ParentRecordId
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1003,1005) )--1c - 1e
	BEGIN
		--creator
		Select @Param_CcEmpIds = CreatedBy From DAS_DD_Project Where ProjectId = @Param_ParentRecordId
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1006) ) --1g
	BEGIN
		--creator
		Select @Param_CcEmpIds = CreatedBy From DAS_DD_Project Where ProjectId = @Param_ParentRecordId

		--supervisor of approver
		SELECT @Param_CcEmpIds = @Param_CcEmpIds + ', ' + ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE _emp.EmpId = @Param_ToEmpId

		--previous approver
		select top 1  @Param_CcEmpIds = @Param_CcEmpIds + ', ' + Authority_EmpId from tblWorkFlowStatus Wf
		where ParentRecordId = @Param_ParentRecordId and WorkflowTypeCode = @Param_WorkFlowCode AND AuthorityStatus = 'A'
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1007) )--1h
	BEGIN
		PRINT 'Need to verify'
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1008) )--1i
	BEGIN
		--other authorities 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('PM','BUH', 'Team Head', 'Team Director')
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1009) )--1j
	BEGIN
		--other authorities 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('SM','DSM')
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1010) )--1k
	BEGIN
		--other authorities 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('DSM','PM','BUH', 'Team Head', 'Team Director')
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1011) )--1l
	BEGIN

		--creator
		Select @Param_CcEmpIds = CreatedBy From DAS_DD_Project Where ProjectId = @Param_ParentRecordId

		--other authorities 
		SELECT @Param_CcEmpIds = @Param_CcEmpIds + ', ' + ISNULL(STRING_AGG(_emp.EmpId, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('SM','DSM','PM','BUH', 'Team Head', 'Team Director')
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1012) )--1l
	BEGIN
		DECLARE @PolicyHours NVARCHAR(MAX), @EscalatedFrom NVARCHAR(MAX);
		--creator
		Select @Param_CcEmpIds = CreatedBy From DAS_DD_Project Where ProjectId = @Param_ParentRecordId

		--supervisor of approver
		SELECT @Param_CcEmpIds = @Param_CcEmpIds + ', ' + ISNULL(STRING_AGG(_emp.ReportTo, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE _emp.EmpId = @Param_ToEmpId

		--escalated from
		EXEC DD_SP_GetEscalatedRoleValue @Param_ParentRecordID = @Param_ParentRecordId , @EscalatedFromRole = @EscalatedFrom OUTPUT ,@CorrespondingValue = @PolicyHours OUTPUT;
		SELECT @Param_CcEmpIds = @Param_CcEmpIds + ', ' + ISNULL(STRING_AGG(_emp.EmpId, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN (@EscalatedFrom)

	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1016) )--1q
	BEGIN
		--Approval Authority who has received the request 
		select top 1 @Param_CcEmpIds = Authority_EmpId from tblWorkFlowStatus Wf
		where ParentRecordId = @Param_ParentRecordId and WorkflowTypeCode = @Param_WorkFlowCode AND AuthorityStatus = 'P'
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1017) )--1r
	BEGIN
		--All other individuals who have rights to the form “Vendor Quotations and Doctor Cheques” 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(UserID, ', '), '') FROM [Security].[dbo].[UserFormRights]
		Where ApplicationCode = 'PharmaCRMv2' and FormID = 'vendorquotation'
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1018) )--2a
	BEGIN
		--Respective BUH and Team Head 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(_emp.EmpId, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('BUH', 'Team Head')
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1019,1021) )--2b   - 2d
	BEGIN
		--Person who has been delegated 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG( EmpId, ', '), '') from DAS_DD_InsertConsentPolicy Where DAS_ID = @Param_ParentRecordId AND EmpId IS NOT NULL 
		
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1020,1023,1026, 1027, 1028) )--2c  - 3a   -3d  - 3e   -4a
	BEGIN
		--Respective BUH and Team Head
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG(_emp.EmpId, ', '), '')  FROM TblEmployee AS _emp
		INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
		INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
		WHERE T.TeamId = @TeamID AND roleMap.Role IN ('BUH', 'Team Head')
		
	END
	ELSE IF(cast(@Param_WorkFlowCode as int) IN( 1024,1025) )--3b  -3c
	BEGIN
		--Person who has been delegated 
		SELECT @Param_CcEmpIds = ISNULL(STRING_AGG( EmpId, ', '), '') from DAS_DD_InsertProofOfReceipt Where DAS_ID = @Param_ParentRecordId AND EmpId IS NOT NULL
	END

END;
