IF OBJECT_ID('dbo.DD_SP_RemainingPORInstallments', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_RemainingPORInstallments
END
GO

CREATE PROCEDURE DD_SP_RemainingPORInstallments
AS
BEGIN

--For Email
	DECLARE @Param_LoginCulture NVARCHAR(MAX) = 'en-GB';
	DECLARE @Param_LoginApplication NVARCHAR(MAX) = 'PharmaCRMv2';
	DECLARE @Param_Module NVARCHAR(MAX) = 'DAS';
	DECLARE @Param_LoginCompanyId INT = 1;
	DECLARE @Param_LoginEmpId INT = 8457;
	DECLARE @Param_LoginUserId NVARCHAR(MAX)='pharmacrm.user';
	DECLARE @Param_FormId NVARCHAR(MAX)= 'proofofreceipt';
	DECLARE @Param_WorkflowCode INT = 1027;
	DECLARE @Param_ParentRecordId INT  = NULL;
	DECLARE @Param_RequestForEmpId INT = 292;
	DECLARE @Param_EntTerminal NVARCHAR(MAX) = '-';
	DECLARE @Param_EntTerminalIP NVARCHAR(MAX) = '-';

	-- Declare variables for cursor
	DECLARE @DASId INT, @RemainingInstallments INT, @LastUploadedOn DATETIME;

	WITH DASWithInstallmentInfo AS (
		SELECT P.DASId,
			   (SELECT TOP 1 UploadedOn 
				FROM DAS_DD_InsertProofOfReceipt 
				WHERE DAS_ID = P.DASId 
				ORDER BY UploadedOn DESC) AS LastUploadedOn,
			   COUNT(*) AS InstallmentsPaid,
			   P.NoofMonths AS TotalInstallment
		FROM DAS_DD_DASProject AS P
		LEFT JOIN DAS_DD_InsertProofOfReceipt AS POR ON POR.DAS_ID = P.DASId
		GROUP BY P.DASId, P.NoofMonths
	)
	SELECT DASId, 
		   TotalInstallment - InstallmentsPaid AS RemainingInstallments, 
		   LastUploadedOn
	INTO #TempDASData
	FROM DASWithInstallmentInfo
	WHERE (TotalInstallment - InstallmentsPaid) > 0  -- Check if there are remaining installments
	AND LastUploadedOn < DATEADD(MONTH, -1, GETDATE()); -- Check if the last installment is over 1 month old
	
	-- Declare cursor
	DECLARE curDAS CURSOR FOR
	SELECT DASId, RemainingInstallments, LastUploadedOn
	FROM #TempDASData;

	OPEN curDAS;

	FETCH NEXT FROM curDAS INTO @DASId, @RemainingInstallments, @LastUploadedOn;

	WHILE @@FETCH_STATUS = 0
	BEGIN
		-- For each DAS record, send email by calling Sp_Workflow_Save
		EXEC Sp_Workflow_Save
			@Param_LoginCulture = @Param_LoginCulture, 
			@Param_LoginApplication = @Param_LoginApplication, 
			@Param_Module = @Param_Module, 
			@Param_LoginCompanyId = @Param_LoginCompanyId,
			@Param_LoginEmpId = @Param_LoginEmpId, 
			@Param_LoginUserId = @Param_LoginUserId, 
			@Param_EntTerminal = @Param_EntTerminal, 
			@Param_EntTerminalIP = @Param_EntTerminalIP,
			@Param_FormId = @Param_FormId, 
			@Param_WorkflowCode = @Param_WorkflowCode, 
			@Param_ParentRecordId = @DASId, -- Use DASId as the ParentRecordId
			@Param_RequestForEmpId = @Param_RequestForEmpId, 
			@ReturnVal = NULL;

		-- Fetch the next row
		FETCH NEXT FROM curDAS INTO @DASId, @RemainingInstallments, @LastUploadedOn;
	END;

	-- Close and deallocate the cursor
	CLOSE curDAS;
	DEALLOCATE curDAS;

	-- Drop temporary table
	DROP TABLE #TempDASData;
END
GO
