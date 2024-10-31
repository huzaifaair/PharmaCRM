USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.Sp_Workflow_GenerateEmailBody_1017', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Sp_Workflow_GenerateEmailBody_1017
END
GO
CREATE PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1017]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1017 Start ---------------------------------------'

	DECLARE @DASProjectId INT;
	DECLARE
	@DASId INT,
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
	@LastClosingMonthOfSales NVARCHAR(225),
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225);

		-- Now you can use the variables as needed

		Set @EmailFormat = (Select dbo.fn_WorkFlow_GetEmailBody(@Param_LoginCulture, @Param_WorkFlowCode, @Param_EmailType))
		Print '@EmailFormat: ' + isNull(@EmailFormat, '')
		Set @EmailFormat =  REPLACE ( @EmailFormat , '</body>' , '' )
		Set @EmailFormat='<div>'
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
				SET @EmailFormat = @EmailFormat + '<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>';
				-- Fetch Brick, Retailer, SalesShare details for the current ProjectId
				DECLARE @VendorName NVARCHAR(100), @Quotation NVARCHAR(100), @Recommended NVARCHAR(50);

				DECLARE VendorCursor CURSOR FOR 
				Select Vendorname,Amount,
				CASE 
					WHEN IsRecommended = 1 THEN 'YES'
					ELSE 'NO'
				END
				from DAS_DD_DASVendorQuotation Where DASId = @Param_ParentRecordId;

				OPEN VendorCursor;
				FETCH NEXT FROM VendorCursor INTO @VendorName, @Quotation, @Recommended;

				-- Add table header for the Brick, Retailer, SalesShare details
				SET @EmailFormat = @EmailFormat + 
				'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
								<th style=''border: 1px solid black; padding: 8px;''>Vendor Name</th>
								<th style=''border: 1px solid black; padding: 8px;''>Quotation (Rs.)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Recommended (Yes/No)</th>
				</tr>';

				WHILE @@FETCH_STATUS = 0
				BEGIN
								-- Add each row of data
								SET @EmailFormat = @EmailFormat + 
								'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
									<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@VendorName,'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Quotation,'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Recommended,'') + '</td>
								</tr>';

				FETCH NEXT FROM VendorCursor INTO @VendorName, @Quotation, @Recommended;
				END

				CLOSE VendorCursor;
				DEALLOCATE VendorCursor;
				SET @EmailFormat = @EmailFormat + '</table><br/><p style=''font-family:Verdana; font-size:8.5pt;''>You may continue with the DAS Approval Process:</p>';

				DECLARE Email CURSOR FOR 
				SELECT 
						P.DASId,(SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy),DP.CreatedBy, DP.UserRole,
						 (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId),
						(SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId),
						DP.SPO_Name,
						DP.CustomerName,
						DP.CustomerSpeciality,
						DP.CustomerCity,
						P.Honorarium,
						P.MonthlyInstallments,
						P.Beneficiary,
						P.PaymentMode,
						FORMAT(TRY_PARSE(LEFT(LastClosingMonth, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy') AS LastClosingMonth, 
						ProjectDuration, 
						FORMAT(TRY_PARSE(LEFT(TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy')  AS TrackingRequest
					FROM DAS_DD_DASProject AS P 
					LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
					WHERE P.DASId = @Param_ParentRecordId;

				OPEN Email    
				FETCH NEXT FROM Email INTO  @DASId, @CreatedByName , @CreatedBy,@CreatedByRole, @Team ,@Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,
				@Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode, @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom;;
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
					SET @EmailFormat = @EmailFormat + 
					'<table style="font-family:Verdana; font-size:8.5pt;">
					  <tr style=''height: 18px;text-align:left;color: black; background-color: white; text-decoration: underline;''>
						<th> DAS Details: </th>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> DAS ID: </th>
						<td> ' + ISNULL(CAST(@DASId AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Request Created by: </th>
						<td> ' + ISNULL(@CreatedByName,'') + ' [' + ISNULL(@CreatedByRole,'') + ']</td>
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
						<td>' + ISNULL(@SPO_Name,'') + '</td>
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

					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO  @DASId, @CreatedByName , @CreatedBy,@CreatedByRole, @Team ,@Territory ,@SPO_Name ,@CustomerName, @CustomerSpeciality , @City,
				@Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode, @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom;       
				END     
				CLOSE Email  
				DEALLOCATE Email

		Set @EmailFormat = @EmailFormat +  '</div>'
		Set @EmailBody = @EmailFormat +  '</table>'
		Print '@EmailFormat3: ' + isNull(@EmailFormat, '')	
		Set @EmailBody = @EmailFormat
		
		Set @ReturnVal = @EmailBody
		Print '--------------------------------------- FINAL BODY START ---------------------------------------'
		print @EmailBody
		Print '--------------------------------------- FINAL BODY END ---------------------------------------'
		return
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1017 End ---------------------------------------'
END
