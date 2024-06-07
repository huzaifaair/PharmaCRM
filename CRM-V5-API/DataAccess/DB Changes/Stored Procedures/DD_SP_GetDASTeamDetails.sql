IF OBJECT_ID('dbo.DD_SP_GetDASTeamDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASTeamDetails
END
GO
--added by : Safra On 22 May 2024
CREATE PROCEDURE DD_SP_GetDASTeamDetails
    @TeamId INT = NULL,
    @Year INT = NULL
AS
BEGIN
    SELECT 
        das.DASId, 
        das.TeamId, 
        das.Honorarium, 
        (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) AS TotalSalesTarget,
        (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) AS SalesAchieved,
        CASE 
            WHEN (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) > 0 
            THEN ROUND(
                (
                    (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) * 100.0 /
                    (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId)
                ), 0
            )
            ELSE NULL 
        END AS SalesAchievedPercentage,
        das.DsDuration,
        CASE 
            WHEN ISNUMERIC(SUBSTRING(das.DsDuration, 1, 2)) = 1 THEN 
                CAST(SUBSTRING(das.DsDuration, 1, 2) AS INT)
            ELSE 
                NULL 
        END AS Month,
        DATEDIFF(month, P.RequestCreatedOn, GETDATE()) AS MonthsPassed,
        CASE 
            WHEN ISNUMERIC(SUBSTRING(das.DsDuration, 1, 2)) = 1 THEN 
                ROUND((CAST(SUBSTRING(das.DsDuration, 1, 2) AS INT) * 100.0 / 12), 0)
            ELSE 
                NULL 
        END AS DurationPercentage,
		P.TrackingRequest as Approvedon
    FROM 
        DAS_DD_Project P 
    INNER JOIN 
        DAS_DD_DASProject das ON das.ProjectId = P.ProjectId 
    INNER JOIN 
        DAS_DD_ProjProduct PP ON das.ProjectId = PP.ProjectId 
    WHERE 
        (@TeamId IS NULL OR das.TeamId = @TeamId)
        AND (@Year IS NULL OR YEAR(P.RequestCreatedOn) = @Year)
    ORDER BY 
        das.DASId ASC;
END
GO
