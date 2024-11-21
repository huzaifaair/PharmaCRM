USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.Sp_Workflow_GenerateEmailBody_1029', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.Sp_Workflow_GenerateEmailBody_1029
END
GO
CREATE PROCEDURE [dbo].[Sp_Workflow_GenerateEmailBody_1029]
	@Param_LoginCulture nvarchar(max) ,@Param_LoginApplication nvarchar(max), @Param_Module nvarchar(max),
	@Param_LoginCompanyId int, @Param_LoginEmpId int, @Param_LoginUserId nvarchar(max), @Param_EntTerminal nvarchar(max), @Param_EntTerminalIP nvarchar(max),
	@Param_WorkflowCode int, @Param_ParentRecordId int, 
	@Param_EmailType int , 

	@ReturnVal nvarchar(max) OUTPUT
As
Begin
	
	Declare @EmailFormat varchar(max)='', @EmailBody varchar(max) = ''
	--Begin Try
		Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1029 Start ---------------------------------------'

	DECLARE @DASProjectId INT;
	CREATE TABLE #DASProgressAndOutcome (
    ProjectId INT,
    Territory NVARCHAR(255),
    SPO_Name NVARCHAR(255),
    CustomerName NVARCHAR(255),
    CustomerSpeciality NVARCHAR(255),
    City NVARCHAR(255),
    AcademicSpeciality NVARCHAR(255),
    Honorarium DECIMAL(18, 2),
    MonthlyInstallments INT,
    ProjectDuration NVARCHAR(255),
    TrackingRequest NVARCHAR(255),
    DasDurationStartDate DATETIMEOFFSET,
    DasDurationEndDate DATETIMEOFFSET,
	SalesTarget INT,
    SalesAchieved DECIMAL(18, 2),
    DurationPassedMonths INT,
    DurationPassedPercentage INT
	);
	DECLARE  @ProjectId INT,
    @Territory NVARCHAR(255),
    @SPO_Name NVARCHAR(255),
    @CustomerName NVARCHAR(255),
    @CustomerSpeciality NVARCHAR(255),
    @City NVARCHAR(255),
    @AcademicSpeciality NVARCHAR(255),
    @Honorarium DECIMAL(18, 2),
    @MonthlyInstallments INT,
    @ProjectDuration NVARCHAR(255),
    @TrackingRequest NVARCHAR(255),
    @DasDurationStartDate DATETIMEOFFSET,
    @DasDurationEndDate DATETIMEOFFSET,
	@SalesTarget INT,
    @SalesAchieved DECIMAL(18, 2),
    @DurationPassedMonths INT,
    @DurationPassedPercentage INT;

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

		-- Insert data into the temporary table from the stored procedure
		Select @DASProjectId = ProjectId from DAS_DD_DASProject Where DASId= @Param_ParentRecordId
		INSERT INTO #ProductMetricsTable (ProductId, Product,LastMnthUnit,LastMnthRate,LastSixMnthAvgUnit,LastSixMnthAvgRate,ExpectedSalesUnit,ExpectedSalesRate, CompetitorProducts)
		EXEC DD_GetProductMetrics @DASProjectId;
		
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

				DECLARE @DASID NVARCHAR(MAX);
				Select @DASID = DASId from DAS_DD_DASProject Where ProjectId = @Param_ParentRecordId 
				INSERT INTO #DASProgressAndOutcome
				EXEC DD_SP_GetDASDetailsForEmail @DASID
				DECLARE Email CURSOR FOR 
				SELECT * FROM #DASProgressAndOutcome

				OPEN Email    
				FETCH NEXT FROM Email INTO @ProjectId, @Territory,@SPO_Name,@CustomerName,@CustomerSpeciality,@City,@AcademicSpeciality,@Honorarium,@MonthlyInstallments,
				@ProjectDuration,@TrackingRequest,@DasDurationStartDate,@DasDurationEndDate,@SalesTarget,@SalesAchieved,@DurationPassedMonths,@DurationPassedPercentage;
			    WHILE @@FETCH_STATUS = 0     
				BEGIN
					SET @EmailFormat = @EmailFormat + 
					'<table style="font-family:Verdana; font-size:8.5pt;">
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>DAS Details: </th>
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
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Academic Service: </th>
						<td>Rs. ' + ISNULL(@AcademicSpeciality,'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Honorarium: </th>
						<td>' + ISNULL(CAST(@Honorarium AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th> Installments: </th>
						<td>' + ISNULL(CAST(@MonthlyInstallments AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Project Duration: </th>
						<td>' + ISNULL(CAST(@ProjectDuration AS VARCHAR(50)),'')  + ' months </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Duration Passed:  </th>
						<td>' + ISNULL(CAST(@DurationPassedMonths AS VARCHAR(50)),'') + ' months ('+ ISNULL(CAST(@DurationPassedPercentage AS VARCHAR(50)),'')+' %) </td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Start Tracking DAS From: </th>
						<td>' +  ISNULL(CAST(@TrackingRequest AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Sales Target for this DAS:  </th>
						<td>Rs. ' +  ISNULL(CAST(@SalesTarget AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px;text-align:left;color: black; background-color: white''>
						<th>Sales Achieved (Rs.):  </th>
						<td>Rs. ' +  ISNULL(CAST(@SalesAchieved AS VARCHAR(50)),'') + '</td>
					</tr>
					<tr style=''height: 18px; text-align: left; color: black; background-color: white''>
						<th>Sales Calculated till:  </th>
						<td>Rs. ' + ISNULL(FORMAT(GETDATE(), 'dd MMMM yyyy'),'') + '</td>
					</tr>
					</table>';
					SET @EmailFormat = @EmailFormat + '<p  style=''width: 100%; font-family:Verdana; font-size:8.5pt;''>Products approved in this DAS:</p>'
						 -- Modify email format to include a new section for product metrics
					SET @EmailFormat = @EmailFormat + 
							'<table style=''border-collapse: collapse; width: 100%; font-family:Verdana; font-size:8.5pt;''>
							  <tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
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
						FETCH NEXT FROM ProductMetricsCursor INTO @ProductId, @Product, @LastMnthUnit, @LastMnthRate, @LastSixMnthAvgUnit, @LastSixMnthAvgRate, @ExpectedSalesUnit, @ExpectedSalesRate, @CompetitorProducts;

						WHILE @@FETCH_STATUS = 0
						BEGIN
							-- Add each row of data
							SET @EmailFormat = @EmailFormat + 
								'<tr style=''height: 18px;text-align:left;color: black; background-color: white;border: 1px solid black;''>
									<td style=''border: 1px solid black; padding: 8px;''>' + @Product + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@LastMnthUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@LastMnthRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@LastSixMnthAvgUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@LastSixMnthAvgRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@ExpectedSalesUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs. ' + ISNULL(CAST(@ExpectedSalesRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> ' + ISNULL(@CompetitorProducts, 'N/A') + '</td>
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
									<th style=''border: 1px solid black; padding: 8px;''>Total</th>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastMnthUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastMnthRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastSixMnthAvgUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalLastSixMnthAvgRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalExpectedSalesUnit AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''> Rs.' + ISNULL(CAST(@TotalExpectedSalesRate AS VARCHAR(50)),'') + '</td>
									<td style=''border: 1px solid black; padding: 8px;''></td>
								</tr></table>';

					Set @SNo=@SNo+1
					FETCH NEXT FROM Email INTO  	@ProjectId, @Territory,@SPO_Name,@CustomerName,@CustomerSpeciality,@City,@AcademicSpeciality,@Honorarium,@MonthlyInstallments,
	@ProjectDuration,@TrackingRequest,@DasDurationStartDate,@DasDurationEndDate,@SalesTarget,@SalesAchieved,@DurationPassedMonths,@DurationPassedPercentage;       
				END     
				CLOSE Email  
				DEALLOCATE Email

		DROP TABLE #ProductMetricsTable;
		Set @EmailFormat = @EmailFormat +  '</div>'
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
	--	Print 'Sp_Workflow_GenerateEmailBody_1029 End ...'
	--End Catch
	Print '--------------------------------------- Sp_Workflow_GenerateEmailBody_1029 End ---------------------------------------'
END
