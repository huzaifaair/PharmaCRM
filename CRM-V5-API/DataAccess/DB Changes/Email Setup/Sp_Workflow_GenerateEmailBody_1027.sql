
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE Sp_Workflow_GenerateEmailBody_1027
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1027 Start ---------------------------------------'

	DECLARE 
	@PORUploadedBy NVARCHAR(255),
	@PORUploadedOn DATETIME,
    @Territory NVARCHAR(255),
    @SPO_Name NVARCHAR(255),
    @CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
    @AcademicService NVARCHAR(255),
    @Honorarium DECIMAL(18,2),
    @MonthlyInstallments INT,
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225);

	
		
		-- Now you can use the variables as needed

DECLARE 
	@PORUploadedBy NVARCHAR(255),
	@PORUploadedOn DATETIME,
    @Territory NVARCHAR(255),
    @SPO_Name NVARCHAR(255),
    @CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
    @AcademicService NVARCHAR(255),
    @Honorarium DECIMAL(18,2),
    @MonthlyInstallments INT,
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225);

			-- Fetch email format
			SET @EmailFormat = ISNULL(dbo.fn_WorkFlow_GetEmailBody(@Param_LoginCulture, @Param_WorkFlowCode, @Param_EmailType), '');
			PRINT '@EmailFormat: ' + @EmailFormat;

			-- Remove body close tag and start table
			SET @EmailFormat = REPLACE(@EmailFormat, '</body>', '');
			SET @EmailFormat += '<table style="font-family:Verdana; font-size:8.5pt;">';

			-- Print updated email format
			PRINT '@EmailFormat1: ' + @EmailFormat;
			PRINT '@Param_ParentRecordId: ' + CAST(@Param_ParentRecordId AS VARCHAR);

			-- Fetch the last proof uploaded by and on
			SELECT TOP 1 
				@PORUploadedBy = ISNULL(vE.Name, ''),
				@PORUploadedOn = TL.DataEntryDateTime
			FROM 
				DAS_DD_TransactionLogTAB AS TL
				INNER JOIN DAS_DD_InsertProofOfReceipt AS POR ON POR.Id = TL.Code
				INNER JOIN vEmployeeAll AS vE ON vE.EmpId = TL.EmpId
			WHERE 
				TL.FormId = 5 
				AND POR.DAS_ID = @Param_ParentRecordId
			ORDER BY 
				TL.DataEntryDateTime DESC;

			-- Print the fetched values
			PRINT '@PORUploadedBy: ' + @PORUploadedBy;
			PRINT '@PORUploadedOn: ' + ISNULL(CAST(@PORUploadedOn AS NVARCHAR(50)), '');

			-- Cursor for email details
			DECLARE Email CURSOR FOR 
			SELECT 
				(SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) AS Territory,
				DP.SPO_Name,
				DP.CustomerName,
				DP.CustomerSpeciality,
				ISNULL((SELECT City FROM SS_City WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)), '-') AS City,
				P.AcademicSpeciality,
				P.Honorarium,
				P.MonthlyInstallments,
				DP.ProjectDuration, 
				FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMMM yyyy') AS TrackingRequest
			FROM 
				DAS_DD_DASProject AS P 
				LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
			WHERE 
				P.DASId = @Param_ParentRecordId;

			OPEN Email;
			FETCH NEXT FROM Email INTO @Territory, @SPO_Name, @CustomerName, @CustomerSpeciality, @City, @AcademicService, @Honorarium, @MonthlyInstallments, @ProjectDuration, @StartTrackingFrom;

			WHILE @@FETCH_STATUS = 0     
			BEGIN
				SET @EmailFormat = @EmailFormat + 
				'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Last Proof Uploaded By:  </th>
					<td>' + ISNULL(@PORUploadedBy, '') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Last Proof Uploaded On: </th>
					<td>' + ISNULL(CAST(@PORUploadedOn AS NVARCHAR(100)), '') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Territory: </th>
					<td>' + ISNULL(@Territory, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Current SPO: </th>
					<td>' + ISNULL(@SPO_Name, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Doctor: </th>
					<td>' + ISNULL(@CustomerName, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Specialty: </th>
					<td>' + ISNULL(@CustomerSpeciality, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>City: </th>
					<td>' + ISNULL(@City, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Academic Service: </th>
					<td>' + ISNULL(@AcademicService, '-') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Honorarium: </th>
					<td>Rs. ' + ISNULL(CAST(@Honorarium AS NVARCHAR(50)), '0.00') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>No. of Installments: </th>
					<td>' + ISNULL(CAST(@MonthlyInstallments AS NVARCHAR(50)), '0') + '</td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Project Duration: </th>
					<td>' + ISNULL(@ProjectDuration, '-') + ' months </td>
				</tr>
				<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
					<th>Start Tracking DAS From: </th>
					<td>' + ISNULL(@StartTrackingFrom, '-') + '</td>
				</tr>';

				FETCH NEXT FROM Email INTO @Territory, @SPO_Name, @CustomerName, @CustomerSpeciality, @City, @AcademicService, @Honorarium, @MonthlyInstallments, @ProjectDuration, @StartTrackingFrom;
			END;

			CLOSE Email;  
			DEALLOCATE Email;
		Set @EmailFormat = @EmailFormat +  '</table>'
		Set @EmailBody = @EmailFormat +  '</table>'
		Print '@EmailFormat3: ' + isNull(@EmailFormat, '')	
		Set @EmailBody = @EmailFormat
		
		Set @ReturnVal = @EmailBody
		Print '--------------------------------------- FINAL BODY START ---------------------------------------'
		print @EmailBody
		Print '--------------------------------------- FINAL BODY END ---------------------------------------'
		return
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1027 End ---------------------------------------'
END
GO
