IF OBJECT_ID('dbo.DD_SP_ConsolidatedCYvsLY', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_ConsolidatedCYvsLY
END
GO
CREATE PROCEDURE DD_SP_ConsolidatedCYvsLY
AS
BEGIN
WITH date_ranges AS (
    SELECT
        'CY' AS period,
        CAST(DATEADD(MONTH, 6, CAST(CAST(YEAR(GETDATE()) AS VARCHAR) + '-01-01' AS DATE)) AS DATE) AS start_date,
        CAST(DATEADD(DAY, -1, DATEADD(YEAR, 1, DATEADD(MONTH, 6, CAST(CAST(YEAR(GETDATE()) AS VARCHAR) + '-01-01' AS DATE)))) AS DATE) AS end_date
    UNION ALL
    SELECT
        'LY' AS period,
        CAST(DATEADD(MONTH, 6, CAST(CAST(YEAR(GETDATE()) - 1 AS VARCHAR) + '-01-01' AS DATE)) AS DATE) AS start_date,
        CAST(DATEADD(DAY, -1, DATEADD(YEAR, 1, DATEADD(MONTH, 6, CAST(CAST(YEAR(GETDATE()) - 1 AS VARCHAR) + '-01-01' AS DATE)))) AS DATE) AS end_date
),
business_totals AS (
    SELECT
        P.ProjectDuration,
        DP.Honorarium,
        (P.ProjectDuration * DP.Honorarium) AS OverallHonorarium,
        P.CreatedOn
    FROM DAS_DD_Project P
    INNER JOIN DAS_DD_DASProject DP ON DP.ProjectId = P.ProjectId
),
filtered_totals AS (
    SELECT
        bt.*,
        dr.period
    FROM business_totals bt
    CROSS JOIN date_ranges dr
    WHERE bt.CreatedOn BETWEEN dr.start_date AND dr.end_date
),
monthly_totals AS (
    SELECT
        period,
        DATEPART(MONTH, CreatedOn) AS month,
        SUM(OverallHonorarium) AS total_overall_honorarium,
        SUM(Honorarium) AS total_honorarium
    FROM filtered_totals
    GROUP BY period, DATEPART(MONTH, CreatedOn)
)

SELECT
    DATENAME(MONTH, DATEADD(MONTH, month, 0) - 1) AS Month,
    CAST(ISNULL(MAX(CASE WHEN period = 'CY' THEN total_overall_honorarium / total_honorarium ELSE NULL END), 0) AS INT) AS CY,
    CAST(ISNULL(MAX(CASE WHEN period = 'LY' THEN total_overall_honorarium / total_honorarium ELSE NULL END), 0) AS INT) AS LY
FROM monthly_totals
GROUP BY month
ORDER BY month;
END
GO
