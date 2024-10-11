IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium
END
GO

-- Create the stored procedure
CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium
    @DoctorCode INT,
    @DASCompletionStatus INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Create temporary table #DoctorAssocitedDASTeams
    CREATE TABLE #DoctorAssocitedDASTeams (
        DASId INT,
        TeamId INT,
        TeamName NVARCHAR(MAX),
        Honorarium DECIMAL(18, 2)
    );

    -- Insert data into #DoctorAssocitedDASTeams
    INSERT INTO #DoctorAssocitedDASTeams
    SELECT
        DP.DASId,
        P.TeamId,
        T.Name AS TeamName,
        DP.Honorarium
    FROM DAS_DD_DASProject DP
    INNER JOIN DAS_DD_Project P ON P.ProjectId = DP.ProjectId
    INNER JOIN SS_Team T ON T.TeamId = P.TeamId
    WHERE P.CustomerCode = @DoctorCode
    AND
    (
        (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --running
        OR
        (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --completed
		OR
        (@DASCompletionStatus = 3) 
    
	);

    -- Calculate honorarium sum and percentage
    WITH TeamHonorariums AS (
        SELECT TeamName, SUM(Honorarium) AS TotalHonorarium
        FROM #DoctorAssocitedDASTeams
        GROUP BY TeamName
    ),
    TotalHonorarium AS (
        SELECT SUM(TotalHonorarium) AS GrandTotalHonorarium
        FROM TeamHonorariums
    )
    SELECT 
        th.TeamName,
        th.TotalHonorarium,
        ROUND((th.TotalHonorarium * 100.0 / t.GrandTotalHonorarium), 2) AS HonorariumPercentage
    FROM TeamHonorariums th
    CROSS JOIN TotalHonorarium t;

    -- Drop temporary table after use
    DROP TABLE #DoctorAssocitedDASTeams;
END;
