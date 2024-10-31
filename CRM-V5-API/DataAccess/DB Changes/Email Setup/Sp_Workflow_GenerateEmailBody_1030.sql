USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.Sp_Workflow_GenerateEmailBody_1030', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Sp_Workflow_GenerateEmailBody_1030
END
GO

CREATE  PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1030]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1030 Start ---------------------------------------'

	CREATE TABLE #ProjectDetails
	(
    DASId INT,
    CreatedBy NVARCHAR(100),
    CreatedOn DATETIME,
    CustomerName NVARCHAR(255),
    CustomerCity NVARCHAR(255),
    AcademicSpeciality NVARCHAR(255),
    Honorarium MONEY,
    TeamName NVARCHAR(100),
    SPO NVARCHAR(100),
    DSM NVARCHAR(100),
    SM NVARCHAR(100),
    BUH NVARCHAR(100),
    TeamHead NVARCHAR(100),
    TeamDirector NVARCHAR(100),
    VerificationDoneon DATETIME,
    VerificationDoneby NVARCHAR(100)
	);

	DECLARE @VerificationOutcome NVARCHAR(50) = NULL;
	DECLARE
	@DASId INT,
    @CreatedBy NVARCHAR(100),
    @CreatedOn DATETIME,
    @CustomerName NVARCHAR(255),
    @CustomerCity NVARCHAR(255),
    @AcademicSpeciality NVARCHAR(255),
    @Honorarium MONEY,
    @TeamName NVARCHAR(100),
    @SPO NVARCHAR(100),
    @DSM NVARCHAR(100),
    @SM NVARCHAR(100),
    @BUH NVARCHAR(100),
    @TeamHead NVARCHAR(100),
    @TeamDirector NVARCHAR(100),
    @VerificationDoneon DATETIME,
    @VerificationDoneby NVARCHAR(100);
	
-- Now you can use the variables as needed


		INSERT INTO #ProjectDetails
		EXEC DD_SP_GetProjectDetailsWithRoles @Param_ParentRecordId

		Set @EmailFormat = (Select dbo.fn_WorkFlow_GetEmailBody(@Param_LoginCulture, @Param_WorkFlowCode, @Param_EmailType))
		Print '@EmailFormat: ' + isNull(@EmailFormat, '')
		Set @EmailFormat =  REPLACE ( @EmailFormat , '</body>' , '' )
		Set @EmailFormat='<div>'
		

		Print '@EmailFormat1: ' + isNull(@EmailFormat, '')

		Print '@Param_ParentRecordId: ' +cast(@Param_ParentRecordId as varchar)

		select @VerificationOutcome = VerficationOutcome from DAS_DD_DASVerificationTable Where DAS_ID = @Param_ParentRecordId
		PRINT '@VerificationOutcome: '+cast(@VerificationOutcome as varchar)

		IF(@VerificationOutcome = 'Positive')
		BEGIN
			Set @EmailFormat= @EmailFormat +'<p><span style=''color: green;''> Verification Outcome :</span><span style=''color: green;''> '+ @VerificationOutcome + '</span></p>'
		END
		ELSE
		BEGIN
			Declare @EmployeeName nvarchar(max)
				Declare @Remarks nvarchar(max)

				Declare @Class nvarchar(max)
				Declare @Class1 nvarchar(max) = '#E1E1E1;'
				Declare @Class2 nvarchar(max) = 'whitesmoke;'
				Set @Class = @Class1

				Declare @SNo int
				Set @SNo=1

				IF CURSOR_STATUS('global', 'Email') >= 0  
				BEGIN  
					CLOSE Email;  
					DEALLOCATE Email;  
				END  

				DECLARE Email CURSOR FOR 
				SELECT * FROM #ProjectDetails

				OPEN Email    
				FETCH NEXT FROM Email INTO  @DASId,@CreatedBy, @CreatedOn,@CustomerName,@CustomerCity,@AcademicSpeciality,@Honorarium,@TeamName,@SPO,@DSM,@SM,
				@BUH,@TeamHead,@TeamDirector,@VerificationDoneon,@VerificationDoneby;
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
				Set @EmailFormat= @EmailFormat +'<p><span style=''color: red;''> Verification Outcome :</span><span style=''color: red;''> '+ ISNULL(@VerificationOutcome, '') + '</span></p>'
		
					SET @EmailFormat = @EmailFormat + 
					'<table style="font-family:Verdana; font-size:8.5pt;">
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> DAS ID: </th>
						<td> ' + ISNULL(CAST(@DASId AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> Creation Date: </th>
						<td> ' + ISNULL(CAST(@CreatedOn AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Created by: </th>
						<td> ' + ISNULL(@CreatedBy,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Academic Service: </th>
						<td>' + ISNULL(@AcademicSpeciality,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Honorarium: </th>
						<td>Rs. ' + ISNULL(CAST(@Honorarium AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Team: </th>
						<td> ' + ISNULL(CAST(@TeamName AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current SPO: </th>
						<td>' + ISNULL(@SPO,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current DSM: </th>
						<td>' + ISNULL(@DSM,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current SM: </th>
						<td>' + ISNULL(@SM,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current BUH: </th>
						<td>' + ISNULL(@BUH,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current Team Head: </th>
						<td>' + ISNULL(@TeamHead,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current Team Director: </th>
						<td>' + ISNULL(@TeamDirector,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Verification Done by: </th>
						<td>' + ISNULL(@VerificationDoneby,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Verification Done On: </th>
						<td>' + ISNULL(CAST(@VerificationDoneon AS VARCHAR(50)),'') + '</td>
					</tr>
					</table>';

					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO @DASId,@CreatedBy, @CreatedOn,@CustomerName,@CustomerCity,@AcademicSpeciality,@Honorarium,@TeamName,@SPO,@DSM,@SM,
				@BUH,@TeamHead,@TeamDirector,@VerificationDoneon,@VerificationDoneby;    
				END     
				CLOSE Email  
				DEALLOCATE Email

		END
		Set @EmailFormat = @EmailFormat +  '</div>'
		Set @EmailBody = @EmailFormat +  '</table>'
		Print '@EmailFormat3: ' + isNull(@EmailFormat, '')	
		Set @EmailBody = @EmailFormat
		
		Set @ReturnVal = @EmailBody
		Print '--------------------------------------- FINAL BODY START ---------------------------------------'
		print @EmailBody
		Print '--------------------------------------- FINAL BODY END ---------------------------------------'
		return
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1030 End ---------------------------------------'
END

GO