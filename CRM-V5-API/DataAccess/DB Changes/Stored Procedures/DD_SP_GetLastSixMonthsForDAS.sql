IF OBJECT_ID('dbo.DD_SP_GetLastSixMonthsForDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetLastSixMonthsForDAS
END
GO


CREATE PROCEDURE DD_SP_GetLastSixMonthsForDAS
    @DAS_Id INT
AS
BEGIN
    DECLARE @GivenDate DATE;

    -- Get the CreatedOn date for the specified DAS Id
    SELECT @GivenDate = CreatedOn
    FROM DAS_DD_DASProject
    WHERE DASId = @DAS_Id;

    WITH LastSixMonthsCTE AS (
      SELECT DATEADD(MONTH, -1, @GivenDate) AS MonthStart, @GivenDate AS MonthEnd
      UNION ALL
      SELECT DATEADD(MONTH, -1, MonthStart), MonthStart
      FROM LastSixMonthsCTE
      WHERE DATEDIFF(MONTH, MonthStart, @GivenDate) < 6
    )
    SELECT 
        FORMAT(MonthStart, 'MMMM') AS MonthName,
        YEAR(MonthStart) AS Year
    FROM LastSixMonthsCTE
    ORDER BY MonthStart DESC;
END;
GO
