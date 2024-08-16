IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport_Main', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport_Main
END
GO

CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport_Main
	@DoctorCode INT,
	@DeviationThreshold INT, 
	@TrackingStartDate DATETIMEOFFSET,
	@TrackingEndDate DATETIMEOFFSET,
	@HonorariumAmount NVARCHAR(MAX) = NULL,
	@Amount INT = NULL,
	--@TrackingStart DATETIME = NULL,
	--@TrackingEnd DATETIME = NULL,
	@TeamId INT = NULL,
	@Region NVARCHAR(MAX) = NULL,
	@District NVARCHAR(MAX) = NULL,
	@TerritoryId NVARCHAR(MAX) = NULL,
	@ProductIds NVARCHAR(MAX) = NULL
AS
BEGIN

	CREATE TABLE #DoctorDASResults(
		DASId INT,
        ProjectId INT,
        TeamId INT,
        TeamName NVARCHAR(MAX),
        CustomerCode INT,
        CustomerName NVARCHAR(MAX),
        CustomerSpeciality NVARCHAR(MAX),
        CustomerClass NVARCHAR(MAX),
        CustomerEnlistedDate DATETIME,
        CreatedOn DATETIME,
        DasDurationStartDate DATETIMEOFFSET,
        DasDurationEndDate DATETIMEOFFSET,
		DASProgress NVARCHAR(MAX),
		DASOutcome NVARCHAR(MAX),
		DASCompletionStatus NVARCHAR(MAX),
		IsSingleTeam BIT
	)
	CREATE TABLE #DoctorReportRunning(
		DASId INT,
		ProjectId INT,
		TeamId INT,
		TeamName NVARCHAR(MAX),
		CustomerCode INT,
		CustomerName NVARCHAR(MAX),
		CustomerSpeciality NVARCHAR(MAX),
		CustomerClass NVARCHAR(MAX),
		CustomerEnlistedDate DATETIME,
		TerritoryId INT,
		Territory NVARCHAR(MAX),
		CityId INT,
		City NVARCHAR(MAX),
		RegionId INT,
		Region NVARCHAR(MAX),
		DistrictId INT,
		District NVARCHAR(MAX),
		PlannedBusiness DECIMAL(18, 2),
		Honorarium DECIMAL(18, 2),
		HonorariumRatio DECIMAL(18, 2),
		CreatedOn DATETIME,
		DasDurationStartDate DATETIMEOFFSET,
		DasDurationEndDate DATETIMEOFFSET,
		Sales DECIMAL(18, 2),
		DASProgress NVARCHAR(MAX),
		DASOutcome NVARCHAR(MAX),
		DASCompletionStatus NVARCHAR(MAX),
		targetAchievementPercentage DECIMAL(18, 2),
		IsSingleTeam BIT
	)
	CREATE TABLE #DoctorReportCompleted(
		DASId INT,
		ProjectId INT,
		TeamId INT,
		TeamName NVARCHAR(MAX),
		CustomerCode INT,
		CustomerName NVARCHAR(MAX),
		CustomerSpeciality NVARCHAR(MAX),
		CustomerClass NVARCHAR(MAX),
		CustomerEnlistedDate DATETIME,
		TerritoryId INT,
		Territory NVARCHAR(MAX),
		CityId INT,
		City NVARCHAR(MAX),
		RegionId INT,
		Region NVARCHAR(MAX),
		DistrictId INT,
		District NVARCHAR(MAX),
		PlannedBusiness DECIMAL(18, 2),
		Honorarium DECIMAL(18, 2),
		HonorariumRatio DECIMAL(18, 2),
		CreatedOn DATETIME,
		DasDurationStartDate DATETIMEOFFSET,
		DasDurationEndDate DATETIMEOFFSET,
		Sales DECIMAL(18, 2),
		DASProgress NVARCHAR(MAX),
		DASOutcome NVARCHAR(MAX),
		DASCompletionStatus NVARCHAR(MAX),
		targetAchievementPercentage DECIMAL(18, 2),
		IsSingleTeam BIT
	)
	CREATE TABLE #TeamBusinessCompleted(
		TeamName NVARCHAR(MAX),
		TeamTotalBusiness DECIMAL(18, 2),
		BusinessPercentage DECIMAL(18, 2)
	)
	CREATE TABLE #TeamHonorariumCompleted(
		TeamName NVARCHAR(MAX),
		TotalHonorarium DECIMAL(18, 2),
		HonorariumPercentage DECIMAL(18, 2)
	)
	CREATE TABLE #SalesCompleted(
		Month NVARCHAR(MAX),
		Year NVARCHAR(MAX),
		Actual DECIMAL(18, 2),
		Planned DECIMAL(18, 2)
	)
	CREATE TABLE #TeamBusinessRunning(
		TeamName NVARCHAR(MAX),
		TeamTotalBusiness DECIMAL(18, 2),
		BusinessPercentage DECIMAL(18, 2)
	)
	CREATE TABLE #TeamHonorariumRunning(
		TeamName NVARCHAR(MAX),
		TotalHonorarium DECIMAL(18, 2),
		HonorariumPercentage DECIMAL(18, 2)
	)
	CREATE TABLE #SalesRunning(
		Month NVARCHAR(MAX),
		Year NVARCHAR(MAX),
		Actual DECIMAL(18, 2),
		Planned DECIMAL(18, 2)
	)
	CREATE TABLE #Summary(
		DASId INT,
		DASCode NVARCHAR(255),
		ProjectId INT,
		CreatedBy NVARCHAR(255),
		CreatedByRole NVARCHAR(255),
		Team NVARCHAR(255),
		Region NVARCHAR(255),
		District NVARCHAR(255),
		Territory NVARCHAR(255),
		Doctor NVARCHAR(255),
		Speciality NVARCHAR(255),
		Honorarium DECIMAL(18, 2),
		HonorariumRatio DECIMAL(18, 2),
		DasDurationStart NVARCHAR(255),
		DasDurationEnd NVARCHAR(255),
		SalesTarget DECIMAL(18, 2),
		SalesAchieved DECIMAL(18, 2),
		DurationPassedMonths INT,
		DurationPassedPercentage DECIMAL(18, 2),
		TimeLeftMonths INT,
		TimeLeftPercentage INT,
		DASProgress NVARCHAR(MAX),
		DASOutcome NVARCHAR(MAX),
		DASCompletionStatus NVARCHAR(MAX),
		IsSingleTeam BIT
	)

	DECLARE @DAS_TYPE_COMPLETED INT = 1; -- 1 = get DAS with  Completed Status
	DECLARE @DAS_TYPE_RUNNING INT = 2; -- 2 = get DAS with  Running/ in progress Status
	
	INSERT INTO #DoctorDASResults
	EXEC DD_SP_DoctorwiseAnalysisReportGetDoctorDASResults @DoctorCode, @TrackingStartDate, @TrackingEndDate, @DeviationThreshold

	INSERT INTO #DoctorReportCompleted
	EXEC DD_SP_DoctorwiseAnalysisReport @DoctorCode, @DAS_TYPE_COMPLETED, @DeviationThreshold 

	INSERT INTO #TeamBusinessCompleted
	EXEC DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness @DoctorCode, @DAS_TYPE_COMPLETED

	INSERT INTO #TeamHonorariumCompleted
	EXEC DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium @DoctorCode, @DAS_TYPE_COMPLETED

	INSERT INTO #SalesCompleted
	EXEC DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales @DoctorCode, @DAS_TYPE_COMPLETED

	INSERT INTO #DoctorReportRunning
	EXEC DD_SP_DoctorwiseAnalysisReport @DoctorCode, @DAS_TYPE_RUNNING, @DeviationThreshold 

	INSERT INTO #TeamBusinessRunning
	EXEC DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness @DoctorCode, @DAS_TYPE_RUNNING

	INSERT INTO #TeamHonorariumRunning
	EXEC DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium @DoctorCode, @DAS_TYPE_RUNNING

	INSERT INTO #SalesRunning
	EXEC DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales @DoctorCode, @DAS_TYPE_RUNNING

	INSERT INTO #Summary
	EXEC DD_SP_DoctorwiseAnalysisReport_DrilldownSummary @DoctorCode, @DeviationThreshold


	SELECT * FROM #DoctorDASResults
	SELECT * FROM #DoctorReportCompleted
	SELECT * FROM #TeamBusinessCompleted
	SELECT * FROM #TeamHonorariumCompleted
	SELECT * FROM #SalesCompleted
	SELECT * FROM #DoctorReportRunning
	SELECT * FROM #TeamBusinessRunning
	SELECT * FROM #TeamHonorariumRunning
	SELECT * FROM #SalesRunning
	SELECT * FROM #Summary


	DROP TABLE #DoctorDASResults
	DROP TABLE #DoctorReportCompleted
	DROP TABLE #TeamBusinessCompleted
	DROP TABLE #TeamHonorariumCompleted
	DROP TABLE #SalesCompleted
	DROP TABLE #DoctorReportRunning
	DROP TABLE #TeamBusinessRunning
	DROP TABLE #TeamHonorariumRunning
	DROP TABLE #SalesRunning
	DROP TABLE #Summary
END
GO
