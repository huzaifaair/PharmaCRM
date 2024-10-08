IF OBJECT_ID('dbo.DD_SP_JobDasVerificationSummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_JobDasVerificationSummary
END
GO


CREATE PROCEDURE DD_SP_JobDasVerificationSummary

AS
BEGIN
	DECLARE @json nvarchar(max); 
	DECLARE @role NVARCHAR(50);
	DECLARE @recipientEmail NVARCHAR(100);
	DECLARE @intimationTime TIME(0);
	DECLARE @currentTime TIME(0) = CAST(GETDATE() AS TIME(0));
	DECLARE @formattedTime NVARCHAR(8);

	--FOR Email
	DECLARE @Param_LoginCulture NVARCHAR(MAX) = 'en-GB';
	DECLARE @Param_LoginApplication NVARCHAR(MAX) = 'PharmaCRMv2';
	DECLARE @Param_Module NVARCHAR(MAX) = 'DAS';
	DECLARE @Param_LoginCompanyId INT = 1;
	DECLARE @Param_LoginEmpId INT = 8457;
	DECLARE @Param_LoginUserId NVARCHAR(MAX)='pharmacrm.user';
	DECLARE @Param_FormId NVARCHAR(MAX)= 'autoskippingapprovalpolicy';
	DECLARE @Param_WorkflowCode INT = 1012;
	DECLARE @Param_ParentRecordId INT = 1;
	DECLARE @Param_RequestForEmpId INT = 8457;
	DECLARE @Param_EntTerminal NVARCHAR(MAX) = '-';
	DECLARE @Param_EntTerminalIP NVARCHAR(MAX) = '-';

	-- Convert current time to 12-hour format
	SET @formattedTime = 
		RIGHT('0' + CAST(DATEPART(HOUR, @currentTime) % 12 AS NVARCHAR(2)), 2) + ':' + 
		RIGHT('0' + CAST(DATEPART(MINUTE, @currentTime) AS NVARCHAR(2)), 2) + ':' + 
		RIGHT('0' + CAST(DATEPART(SECOND, @currentTime) AS NVARCHAR(2)), 2) + ' ' + 
		CASE 
			WHEN DATEPART(HOUR, @currentTime) < 12 THEN 'AM' 
			ELSE 'PM' 
		END;

	SELECT @json = Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 1; --email intimation policy

	SET @role = JSON_VALUE(@json, '$.DASVerificationSummary.Role');
	SET @recipientEmail = JSON_VALUE(@json, '$.DASVerificationSummary.Email');
	SET @intimationTime = JSON_VALUE(@json, '$.DASVerificationSummary.IntimationTime');
	
	PRINT 'Initiated Time' + CAST(@intimationTime as nvarchar(max))
	PRINT 'Formatted Current Time'+ CAST(@formattedTime as nvarchar(max))
    IF @formattedTime >= @intimationTime AND @formattedTime < DATEADD(HOUR, 1, @intimationTime)
    BEGIN
	  Print 'Its Time to send summary'

        -- Call a email sending procedure
      EXEC Sp_Workflow_Save
			@Param_LoginCulture = @Param_LoginCulture, @Param_LoginApplication = @Param_LoginApplication, @Param_Module = @Param_Module, @Param_LoginCompanyId = @Param_LoginCompanyId,
			@Param_LoginEmpId = @Param_LoginEmpId, @Param_LoginUserId = @Param_LoginUserId, @Param_EntTerminal = @Param_EntTerminal, @Param_EntTerminalIP = @Param_EntTerminalIP,
			@Param_FormId = @Param_FormId, @Param_WorkflowCode = @Param_WorkflowCode, @Param_ParentRecordId = @Param_ParentRecordId, @Param_RequestForEmpId = @Param_RequestForEmpId, @ReturnVal = NULL;
    END
	ELSE 
	BEGIN
	  Print 'Not Time yet'
	END
END
GO
