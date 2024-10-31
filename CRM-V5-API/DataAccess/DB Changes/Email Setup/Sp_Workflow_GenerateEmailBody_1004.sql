USE [PharmaCRM]
GO
/****** Object:  StoredProcedure [dbo].[Sp_Workflow_GenerateEmailBody_1004]    Script Date: 23-Sep-24 1:59:11 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1004]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1004 Start ---------------------------------------'

	DECLARE 
    @DASId INT,
    @ProjectId INT,
    @CreatedByName NVARCHAR(255),
    @CreatedBy INT,
    @CreatedByRole NVARCHAR(255),
    @Team NVARCHAR(255),
    @Territory NVARCHAR(255),
    @SPO_Name NVARCHAR(255),
    @CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
    @Honorarium DECIMAL(18,2),
    @MonthlyInstallments INT,
    @Beneficiary NVARCHAR(255),
    @PaymentMode NVARCHAR(50),
	@ProjectDuration NVARCHAR(50),
	@StartTrackingFrom NVARCHAR(50),
	@PaymentDetails NVARCHAR(MAX);
	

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
				P.DASId, DP.ProjectId,(SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy),DP.CreatedBy, DP.UserRole,
				 (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId),
				(SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId),
				DP.SPO_Name,
				DP.CustomerName,
				DP.CustomerSpeciality,
				DP.CustomerCity,
				P.Honorarium,
				P.MonthlyInstallments,
				CASE 
					WHEN P.Beneficiary = 0 THEN 'Doctor'
					WHEN P.Beneficiary = 1 THEN 'Employee (Field Force)'
					WHEN P.Beneficiary = 2 THEN 'Vendor (Local)'
					WHEN P.Beneficiary = 3 THEN 'Vendor (Head Office)'
					ELSE 'N/A' -- Default value 
				END AS Beneficiary,
				CASE 
					WHEN P.PaymentMode = 0 THEN 'Online'
					WHEN P.PaymentMode = 1 THEN 'Cheque'
					ELSE 'N/A'
				END AS PaymentMode,
				DP.ProjectDuration, 
				FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy')  AS TrackingRequest,
				CASE 
				  WHEN P.PaymentMode = 0 THEN P.BankName
				  WHEN P.PaymentMode = 1 THEN P.TitleOfAccount
				  ELSE 'N/A'
				END AS PaymentDetails
			FROM DAS_DD_DASProject AS P 
			LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
			WHERE P.DASId = @Param_ParentRecordId;


				OPEN Email    
				FETCH NEXT FROM Email INTO  @DASId,@ProjectId, @CreatedByName , @CreatedBy,@CreatedByRole, @Team ,@Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,
				@Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode , @ProjectDuration , @StartTrackingFrom,@PaymentDetails;
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> DAS ID: </th>
						<td><a href=''https://pharmacrm.page.link/?link=https://pharmaCRM.com&apn=com.pharmaCRM&formid=DAS_Pending_Approval''> ' + ISNULL(CAST(@DASId AS VARCHAR(50)), '') + ' </a>
						</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Request Created by: </th>
						<td> ' + ISNULL(@CreatedByName, '') + ' [' + ISNULL(@CreatedByRole, '') + ']</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Team: </th>
						<td>' + ISNULL(@Team, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Territory: </th>
						<td>' + ISNULL(@Territory, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current SPO: </th>
						<td>' + ISNULL(@SPO_Name, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Doctor: </th>
						<td>' + ISNULL(@CustomerName, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Specialty: </th>
						<td>' + ISNULL(@CustomerSpeciality, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>City: </th>
						<td>' + ISNULL(@City, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Honorarium: </th>
						<td>Rs. ' + ISNULL(CAST(@Honorarium AS VARCHAR(50)), '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>No. of Installments: </th>
						<td>' + ISNULL(CAST(@MonthlyInstallments AS VARCHAR(50)), '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Beneficiary:</th>
						<td>' + ISNULL(@Beneficiary, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Payment Mode: </th>
						<td>' + ISNULL(@PaymentMode, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Payment Details: </th>
						<td>' + ISNULL(CAST(@PaymentDetails AS VARCHAR(50)), '') + '</td>
					</tr></table>';
					Set @EmailFormat= @EmailFormat + '<table style="border-collapse: collapse;font-family:Verdana; font-size:8.5pt;">'
					    -- Fetch Brick, Retailer, SalesShare details for the current ProjectId
					DECLARE @Brick NVARCHAR(100), @Retailer NVARCHAR(100), @SalesShare FLOAT;

					DECLARE BrickCursor CURSOR FOR 
					SELECT PM.Brick, R.Retailer, PM.SalesShare 
					FROM DAS_DD_ProjMedical PM
					INNER JOIN SS_Retailer R ON PM.MedicalStoreId = R.RetailerID
					WHERE PM.ProjectId = @ProjectId;

					OPEN BrickCursor;
					FETCH NEXT FROM BrickCursor INTO @Brick, @Retailer, @SalesShare;

					-- Add table header for the Brick, Retailer, SalesShare details
					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
						<th style=''border: 1px solid black; padding: 8px;''>Brick Name</th>
						<th style=''border: 1px solid black; padding: 8px;''>Medical Store</th>
						<th style=''border: 1px solid black; padding: 8px;''>Sales Share %</th>
					</tr>';

					WHILE @@FETCH_STATUS = 0
					BEGIN
						-- Add each row of data
						SET @EmailFormat = @EmailFormat + 
						'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
							<td style=''border: 1px solid black; padding: 8px;''>' + @Brick + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + @Retailer + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + CAST(@SalesShare AS VARCHAR(50)) + '</td>
						</tr>';

						FETCH NEXT FROM BrickCursor INTO @Brick, @Retailer, @SalesShare;
					END

					CLOSE BrickCursor;
					DEALLOCATE BrickCursor;
					Set @EmailFormat= @EmailFormat + '</table><table style="font-family:Verdana; font-size:8.5pt;">'
					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Project Duration: </th>
						<td>' + @ProjectDuration + ' months </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Start Tracking DAS From: </th>
						<td>' + @StartTrackingFrom + '</td>
					</tr>';

					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO @DASId,@ProjectId , @CreatedByName , @CreatedBy,@CreatedByRole, @Team ,@Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,
					@Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode, @ProjectDuration , @StartTrackingFrom,@PaymentDetails;       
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
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1004 End ---------------------------------------'
END