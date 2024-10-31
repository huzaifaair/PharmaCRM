USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.Sp_Workflow_GenerateEmailBody_1005', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Sp_Workflow_GenerateEmailBody_1005
END
GO

CREATE PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1005]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1005 Start ---------------------------------------'


	DECLARE @DASProjectId INT;
	DECLARE
	@DASId INT,
	@ProjectId INT,
	@RequestCreatedBy NVARCHAR(225),
	@RequestCreatedByRole NVARCHAR(255),
	@Team NVARCHAR(225),
	@Territory NVARCHAR(225),
	@CurrentSPO NVARCHAR(225),
	@CustomerCode NVARCHAR(255),
	@CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
	@Honorarium DECIMAL(18,2),
    @MonthlyInstallments INT,
    @Beneficiary NVARCHAR(255),
    @PaymentMode NVARCHAR(50),
	@LastClosingMonthOfSales NVARCHAR(225),
	@ProjectDuration NVARCHAR(225),
	@StartTrackingFrom  NVARCHAR(225),
	@PaymentDetails NVARCHAR(MAX);
	-- Declare variables for the product metrics
	DECLARE @ProductId NVARCHAR(100),
			@Product NVARCHAR(100),
			@LastMnthUnit INT,
			@LastMnthRate INT,
			@LastSixMnthAvgUnit INT,
			@LastSixMnthAvgRate INT,
			@ExpectedSalesUnit INT,
			@ExpectedSalesRate INT,
			@CompetitorProducts NVARCHAR(MAX);

	DECLARE @TotalLastMnthUnit INT = 0,
        @TotalLastMnthRate INT = 0,
        @TotalLastSixMnthAvgUnit INT = 0,
        @TotalLastSixMnthAvgRate INT = 0,
        @TotalExpectedSalesUnit INT = 0,
        @TotalExpectedSalesRate INT = 0;
		-- Create a table variable to store the results from the stored procedure
	  CREATE TABLE #ProductMetricsTable (
		ProductId NVARCHAR(100),
		Product NVARCHAR(100),
		LastMnthUnit INT,
		LastMnthRate INT,
		LastSixMnthAvgUnit INT,
		LastSixMnthAvgRate INT,
		ExpectedSalesUnit INT,
		ExpectedSalesRate INT,
		CompetitorProducts NVARCHAR(MAX)
		);
		CREATE TABLE #TeamHonorariumCompleted(
			TeamName NVARCHAR(MAX),
			TotalHonorarium DECIMAL(18, 2),
			HonorariumPercentage DECIMAL(18, 2)
		)

		Select @DASProjectId = ProjectId from DAS_DD_DASProject Where DASId= @Param_ParentRecordId
		-- Insert data into the temporary table from the stored procedure
		INSERT INTO #ProductMetricsTable (ProductId, Product,LastMnthUnit,LastMnthRate,LastSixMnthAvgUnit,LastSixMnthAvgRate,ExpectedSalesUnit,ExpectedSalesRate, CompetitorProducts)
		EXEC DD_GetProductMetrics @DASProjectId;
		

		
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
					DP.DASId,
					P.ProjectId, 
					(SELECT Name FROM vEmployeeAll WHERE EmpId = P.CreatedBy) AS CreatedBy, 
					P.UserRole, 
					(SELECT TOP 1 Name FROM SS_Team WHERE TeamId = P.TeamId) AS TeamName, 
					(SELECT TOP 1 TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) AS Territory,
					P.SPO_Name,
					P.CustomerCode,
					P.CustomerName, 
					P.CustomerSpeciality, 
					P.CustomerCity,
					DP.Honorarium,
					DP.MonthlyInstallments,
					CASE 
						WHEN DP.Beneficiary = 0 THEN 'Doctor'
						WHEN DP.Beneficiary = 1 THEN 'Employee (Field Force)'
						WHEN DP.Beneficiary = 2 THEN 'Vendor (Local)'
						WHEN DP.Beneficiary = 3 THEN 'Vendor (Head Office)'
						ELSE 'N/A' -- Default value 
					END AS Beneficiary,
					CASE 
						WHEN DP.PaymentMode = 0 THEN 'Online'
						WHEN DP.PaymentMode = 1 THEN 'Cheque'
						ELSE 'N/A'
					END AS PaymentMode,
					FORMAT(TRY_PARSE(LEFT(P.LastClosingMonth, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy') AS LastClosingMonth, 
					P.ProjectDuration, 
					FORMAT(TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'),  'MMMM yyyy')  AS TrackingRequest,
					CASE 
					  WHEN DP.PaymentMode = 0 THEN DP.BankName
					  WHEN DP.PaymentMode = 1 THEN DP.TitleOfAccount
					  ELSE 'N/A'
					END AS PaymentDetails
				FROM DAS_DD_Project AS P
				INNER JOIN DAS_DD_DASProject AS DP ON P.ProjectId = DP.ProjectId 
				WHERE DP.DasID = @Param_ParentRecordId;

				OPEN Email    
				FETCH NEXT FROM Email INTO @DASId, @ProjectId , @RequestCreatedBy , @RequestCreatedByRole , @Team , @Territory , @CurrentSPO,@CustomerCode , @CustomerName , @CustomerSpeciality ,
				@City,@Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode , @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom,@PaymentDetails;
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
						<td> ' + ISNULL(@RequestCreatedBy, '') + ' [' + ISNULL(@RequestCreatedByRole, '') + ']</td>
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
						<td>' + ISNULL(@CurrentSPO, '') + '</td>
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
						<td>' + ISNULL(CAST(@PaymentDetails AS VARCHAR), 'N/A') + '</td>
					</tr></table>';
					SET @EmailFormat = @EmailFormat + '<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>';

					    -- Fetch Brick, Retailer, SalesShare details for the current ProjectId
					DECLARE @Brick NVARCHAR(100), @Retailer NVARCHAR(100), @SalesShare FLOAT;

					DECLARE BrickCursor CURSOR FOR 
					SELECT PM.Brick, R.Retailer, PM.SalesShare 
					FROM DAS_DD_ProjMedical PM
					INNER JOIN SS_Retailer R ON PM.MedicalStoreId = R.RetailerID
					WHERE PM.ProjectId = @DASProjectId;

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
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Brick, '') + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(@Retailer, '') + '</td>
							<td style=''border: 1px solid black; padding: 8px;''>' + ISNULL(CAST(@SalesShare AS VARCHAR(50)), '') + '</td>
						</tr>';

						FETCH NEXT FROM BrickCursor INTO @Brick, @Retailer, @SalesShare;
					END

					CLOSE BrickCursor;
					DEALLOCATE BrickCursor;
					Set @EmailFormat= @EmailFormat + '</table><table style="font-family:Verdana; font-size:8.5pt;">'

					SET @EmailFormat = @EmailFormat + 
					'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Last Closing month of Sales: </th>
						<td>' + ISNULL(@LastClosingMonthOfSales, '') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Project Duration: </th>
						<td>' + ISNULL(@ProjectDuration, '') + ' months </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Start Tracking DAS From: </th>
						<td>' + ISNULL(@StartTrackingFrom, '') + '</td>
					</tr>';
					SET @EmailFormat = @EmailFormat + '</table>';
						SET @EmailFormat = @EmailFormat + '<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>';
					
						 -- Modify email format to include a new section for product metrics
					SET @EmailFormat = @EmailFormat + 
							'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
								<th style=''border: 1px solid black; padding: 8px;''>Product</th>
								<th style=''border: 1px solid black; padding: 8px;''>Sales in last closing Month (Units)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Sales in last closing Month (Rs.)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Avg. Sales in last closing Month (Units)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Avg. Sales in last closing Month (Rs.)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Average Sales per month expected during Project Period (Units)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Average Sales per month expected during Project Period (Rs.)</th>
								<th style=''border: 1px solid black; padding: 8px;''>Competitors </th>
							</tr>';

						-- Loop through the data and add to the email format
						DECLARE ProductMetricsCursor CURSOR FOR
						SELECT * FROM #ProductMetricsTable;

						OPEN ProductMetricsCursor;
						FETCH NEXT FROM ProductMetricsCursor INTO  @ProductId, @Product, @LastMnthUnit, @LastMnthRate, @LastSixMnthAvgUnit, @LastSixMnthAvgRate, @ExpectedSalesUnit, @ExpectedSalesRate, @CompetitorProducts;

						WHILE @@FETCH_STATUS = 0
						BEGIN
							-- Add each row of data
							SET @EmailFormat = @EmailFormat + 
								'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
									<td>' + @Product + '</td>
									<td> Rs. ' + ISNULL(CAST(@LastMnthUnit AS VARCHAR(50)), '') + '</td>
									<td> Rs. ' + ISNULL(CAST(@LastMnthRate AS VARCHAR(50)), '') + '</td>
									<td> Rs. ' + ISNULL(CAST(@LastSixMnthAvgUnit AS VARCHAR(50)), '') + '</td>
									<td> Rs. ' + ISNULL(CAST(@LastSixMnthAvgRate AS VARCHAR(50)), '') + '</td>
									<td> Rs. ' + ISNULL(CAST(@ExpectedSalesUnit AS VARCHAR(50)), '') + '</td>
									<td> Rs. ' + ISNULL(CAST(@ExpectedSalesRate AS VARCHAR(50)), '') + '</td>
									<td> ' + ISNULL(@CompetitorProducts, 'N/A') + '</td>
								</tr>';

							-- Accumulate sums
							SET @TotalLastMnthUnit = @TotalLastMnthUnit + ISNULL(@LastMnthUnit, 0);
							SET @TotalLastMnthRate = @TotalLastMnthRate + ISNULL(@LastMnthRate, 0);
							SET @TotalLastSixMnthAvgUnit = @TotalLastSixMnthAvgUnit + ISNULL(@LastSixMnthAvgUnit, 0);
							SET @TotalLastSixMnthAvgRate = @TotalLastSixMnthAvgRate + ISNULL(@LastSixMnthAvgRate, 0);
							SET @TotalExpectedSalesUnit = @TotalExpectedSalesUnit + ISNULL(@ExpectedSalesUnit, 0);
							SET @TotalExpectedSalesRate = @TotalExpectedSalesRate + ISNULL(@ExpectedSalesRate, 0);

						
							FETCH NEXT FROM ProductMetricsCursor INTO @ProductId, @Product, @LastMnthUnit, @LastMnthRate, @LastSixMnthAvgUnit, @LastSixMnthAvgRate, @ExpectedSalesUnit, @ExpectedSalesRate, @CompetitorProducts;
						END


					-- Close and deallocate the cursor
						CLOSE ProductMetricsCursor;
						DEALLOCATE ProductMetricsCursor;
							-- Add the summary row with totals
							SET @EmailFormat = @EmailFormat + 
								'<tr style=''height: 18px;text-align:left;color: black; background-color: #f2f2f2;border: 1px solid black;''>
									<th>Total</th>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastMnthUnit AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastMnthRate AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastSixMnthAvgUnit AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastSixMnthAvgRate AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalExpectedSalesUnit AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalExpectedSalesRate AS VARCHAR(50)), '') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''></td>
								</tr></table>';
					-- Loop through each team and append team name and honorarium percentage to email format
					INSERT INTO #TeamHonorariumCompleted
					EXEC DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium @CustomerCode, 3
					
					DECLARE @TeamName NVARCHAR(MAX), @HonorariumPercentage DECIMAL(18, 2);
					DECLARE TeamCursor CURSOR FOR 
					SELECT TeamName, HonorariumPercentage FROM #TeamHonorariumCompleted;
					SET @EmailFormat = @EmailFormat + '<table  style="font-family:Verdana; font-size:8.5pt;">
						<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
							<th> Team Share: </th>
						</tr>';
					
					OPEN TeamCursor;
					FETCH NEXT FROM TeamCursor INTO @TeamName, @HonorariumPercentage;

					WHILE @@FETCH_STATUS = 0
					BEGIN
						SET @EmailFormat = @EmailFormat + 
						'<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
							<th>' + ISNULL(@TeamName, '') + ': </th>
							<td>' + ISNULL(CAST(@HonorariumPercentage AS NVARCHAR(10)),'') + '%</td>
						</tr>';
    
						FETCH NEXT FROM TeamCursor INTO @TeamName, @HonorariumPercentage;
					END

					CLOSE TeamCursor;
					DEALLOCATE TeamCursor;

					-- Drop the temporary table
					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO @DASId, @ProjectId , @RequestCreatedBy , @RequestCreatedByRole , @Team , @Territory , @CurrentSPO ,@CustomerCode, @CustomerName , @CustomerSpeciality ,
				@City, @Honorarium ,@MonthlyInstallments, @Beneficiary ,@PaymentMode , @LastClosingMonthOfSales , @ProjectDuration , @StartTrackingFrom,@PaymentDetails ;       
				END     
				CLOSE Email  
				DEALLOCATE Email

		DROP TABLE #ProductMetricsTable;
		DROP TABLE #TeamHonorariumCompleted;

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
	--	Print 'Sp_Workflow_GenerateEmailBody_1005 End ...'
	--End Catch
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1005 End ---------------------------------------'
END
