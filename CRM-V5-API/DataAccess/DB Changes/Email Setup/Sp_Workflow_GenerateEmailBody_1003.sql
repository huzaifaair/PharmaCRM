USE [PharmaCRM]
GO
/****** Object:  StoredProcedure [dbo].[Sp_Workflow_GenerateEmailBody_1003]    Script Date: 23-Sep-24 1:49:10 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
 ALTER PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1003]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1003 Start ---------------------------------------'

	DECLARE
	@ProjectId INT,
	@RequestCreatedBy NVARCHAR(225),
	@RequestCreatedByRole NVARCHAR(255),
	@Team NVARCHAR(225),
	@Territory NVARCHAR(225),
	@CurrentSPO NVARCHAR(225),
	@CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
	@LastClosingMonthOfSales NVARCHAR(225),
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225);

		-- Now you can use the variables as needed

		Set @EmailFormat = (Select dbo.fn_WorkFlow_GetEmailBody(@Param_LoginCulture, @Param_WorkFlowCode, @Param_EmailType))
		Print '@EmailFormat: ' + isNull(@EmailFormat, '')
		Set @EmailFormat =  REPLACE ( @EmailFormat , '</body>' , '' )
		Set @EmailFormat='<table style="font-family:Verdana; font-size:8.5pt;">'
		SET @EmailFormat = @EmailFormat + '<tr style=''height: 18px;text-align:left;color: black; background-color: white;  text-decoration: underline;''>
						<th> Project Details: </th></tr>'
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
					ProjectId, 
					(SELECT Name FROM vEmployeeAll WHERE EmpId = CreatedBy) AS CreatedBy, 
					UserRole, 
					(SELECT TOP 1 Name FROM SS_Team WHERE TeamId = DAS_DD_Project.TeamId) AS TeamName, 
					(SELECT TOP 1 TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DAS_DD_Project.TerritoryId) AS Territory,
					SPO_Name,
					CustomerName, 
					CustomerSpeciality, 
					CustomerCity,
					FORMAT(TRY_PARSE(LEFT(LastClosingMonth, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy') AS LastClosingMonth, 
					ProjectDuration, 
					FORMAT(TRY_PARSE(LEFT(TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy')  AS TrackingRequest 
				FROM DAS_DD_Project WHERE ProjectId = @Param_ParentRecordId;

				OPEN Email    
				FETCH NEXT FROM Email INTO @ProjectId , @RequestCreatedBy , @RequestCreatedByRole , @Team , @Territory , @CurrentSPO , @CustomerName , @CustomerSpeciality ,
				@City , @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom;
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> Project ID: </th>
						<td><a href=''https://pharmacrm.page.link/?link=https://pharmaCRM.com&apn=com.pharmaCRM&formid=DAS_Pending_Approval''> ' + ISNULL(CAST(@ProjectId AS VARCHAR(50)),'') + ' </a>
						</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Request Created by: </th>
						<td> ' + ISNULL(@RequestCreatedBy,'') + ' [' + ISNULL(@RequestCreatedByRole,'') + ']</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Team: </th>
						<td>' + ISNULL(@Team,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Territory: </th>
						<td>' + ISNULL(@Territory,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Current SPO: </th>
						<td>' + ISNULL(@CurrentSPO,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Doctor: </th>
						<td>' + ISNULL(@CustomerName,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Specialty: </th>
						<td>' + ISNULL(@CustomerSpeciality,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>City: </th>
						<td>' + ISNULL(@City,'') + '</td>
					</tr></table>';
					SET @EmailFormat = @EmailFormat + '<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>';

					    -- Fetch Brick, Retailer, SalesShare details for the current ProjectId
					DECLARE @Brick NVARCHAR(100), @Retailer NVARCHAR(100), @SalesShare FLOAT;

					DECLARE BrickCursor CURSOR FOR 
					SELECT PM.Brick, R.Retailer, PM.SalesShare 
					FROM DAS_DD_ProjMedical PM
					INNER JOIN SS_Retailer R ON PM.MedicalStoreId = R.RetailerID
					WHERE PM.ProjectId = @Param_ParentRecordId;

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
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Brick,'') + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Retailer,'') + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(CAST(@SalesShare AS VARCHAR(50)),'') + '</td>
						</tr>';

						FETCH NEXT FROM BrickCursor INTO @Brick, @Retailer, @SalesShare;
					END

					CLOSE BrickCursor;
					DEALLOCATE BrickCursor;
					SET @EmailFormat = @EmailFormat + '</table>';
					SET @EmailFormat = @EmailFormat + 
					'<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>
					  <tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Project Duration: </th>
						<td>' + ISNULL(@ProjectDuration,'') + ' months </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Start Tracking DAS From: </th>
						<td>' + ISNULL(@StartTrackingFrom,'') + '</td>
					</tr>';
					
	
					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO @ProjectId , @RequestCreatedBy , @RequestCreatedByRole , @Team , @Territory , @CurrentSPO , @CustomerName , @CustomerSpeciality ,
				@City , @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom ;       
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
	--End Try
	--Begin Catch
	--	Set @ReturnVal = 'ERROR'
	--	Print 'Sp_Workflow_GenerateEmailBody_1003 End ...'
	--End Catch
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1003 End ---------------------------------------'
END
