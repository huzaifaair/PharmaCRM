
USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.Sp_Workflow_GenerateEmailBody_1024', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Sp_Workflow_GenerateEmailBody_1024
END
GO

CREATE PROCEDURE Sp_Workflow_GenerateEmailBody_1024
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1024 Start ---------------------------------------'

	DECLARE 
    @Territory NVARCHAR(255),
    @SPO_Name NVARCHAR(255),
    @CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
    @AcademicService NVARCHAR(255),
    @Honorarium DECIMAL(18,2),
    @MonthlyInstallments INT,
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225),
	@ProofNumber NVARCHAR(225);

	

-- Now you can use the variables as needed

		Set @EmailFormat = (Select dbo.fn_WorkFlow_GetEmailBody(@Param_LoginCulture, @Param_WorkFlowCode, @Param_EmailType))
		Print '@EmailFormat: ' + isNull(@EmailFormat, '')
		Set @EmailFormat =  REPLACE ( @EmailFormat , '</body>' , '' )
		Set @EmailFormat='<table style="font-family:Verdana; font-size:8.5pt;">'
		Print '@EmailFormat1: ' + isNull(@EmailFormat, '')

				Print '@Param_ParentRecordId: ' +cast(@Param_ParentRecordId as varchar)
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


				Declare @AllDIDs nvarchar(max)
				Select @AllDIDs=a.AllDID From tblDistrictTerritoriesDetailNew a inner join tblDistrictTerritoriesDetailNewHistory b on  a.DID = b.AllDID  
				Where a.DID=@Param_ParentRecordId
				DECLARE Email CURSOR FOR 

				SELECT 
				(SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId),
				DP.SPO_Name,
				DP.CustomerName,
				DP.CustomerSpeciality,
				ISNULL((SELECT City FROM SS_City WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)), '-'),
				P.AcademicSpeciality,
				P.Honorarium,
				P.MonthlyInstallments,
				DP.ProjectDuration, 
				FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy')  AS TrackingRequest,
				(CONVERT(VARCHAR(10),(select count(*) UploadConset from DAS_DD_InsertProofOfReceipt where DAS_ID = P.DASId)) +' /'+  CONVERT(VARCHAR(10), p.NoofMonths ))as UploadConsent
				FROM DAS_DD_DASProject AS P 
				LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
				WHERE P.DASId = @Param_ParentRecordId;


				OPEN Email    
				FETCH NEXT FROM Email INTO @Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,@AcademicService,
					@Honorarium ,@MonthlyInstallments, @ProjectDuration , @StartTrackingFrom,@ProofNumber;   
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white; text-decoration:underline;''>
						<th>DAS Details: </th>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Territory: </th>
						<td>' + @Territory + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current SPO: </th>
						<td>' + @SPO_Name + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Doctor: </th>
						<td>' + @CustomerName + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Specialty: </th>
						<td>' + @CustomerSpeciality + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>City: </th>
						<td>' + @City + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Academic Service: </th>
						<td>' + @AcademicService + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Honorarium: </th>
						<td>Rs. ' + CAST(@Honorarium AS VARCHAR(50)) + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>No. of Installments: </th>
						<td>' + CAST(@MonthlyInstallments AS VARCHAR(50)) + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Project Duration: </th>
						<td>' + @ProjectDuration + ' months </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
							<th>Start Tracking DAS From: </th>
							<td>' + @StartTrackingFrom + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
							<th> Proof Number: </th>
							<td>' + @ProofNumber + '</td>
					</tr>
					';

					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO  @Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,@AcademicService,
					@Honorarium ,@MonthlyInstallments, @ProjectDuration , @StartTrackingFrom,@ProofNumber;          
				END     
				CLOSE Email  
				DEALLOCATE Email


		Set @EmailFormat = @EmailFormat +  '</table>'
		Set @EmailBody = @EmailFormat +  '</table>'
		Print '@EmailFormat3: ' + isNull(@EmailFormat, '')	
		Set @EmailBody = @EmailFormat
		
		Set @ReturnVal = @EmailBody
		Print '--------------------------------------- FINAL BODY START ---------------------------------------'
		print @EmailBody
		Print '--------------------------------------- FINAL BODY END ---------------------------------------'
		return
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1024 End ---------------------------------------'
END
GO
