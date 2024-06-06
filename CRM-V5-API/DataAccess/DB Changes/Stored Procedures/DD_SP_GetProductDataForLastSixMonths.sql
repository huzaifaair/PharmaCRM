IF OBJECT_ID('dbo.DD_SP_GetProductDataForLastSixMonths', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProductDataForLastSixMonths
END
GO

--added by : Safra On 24 May 2024
CREATE PROCEDURE DD_SP_GetProductDataForLastSixMonths
   @DASID INT
AS
BEGIN
    DECLARE @GivenDate DATE;
    DECLARE @ProjectID INT;
    DECLARE @ProductIDs NVARCHAR(MAX) = '';

    -- Get CreatedOn date and ProjectId from DAS_DD_DASProject table
    SELECT TOP 1 @GivenDate = dp.CreatedOn,
                 @ProjectID = dp.ProjectId
    FROM DAS_DD_DASProject dp
    WHERE dp.DASID = @DASID
    ORDER BY dp.CreatedOn DESC;

    -- Get ProductId from DAS_DD_ProjProduct table
    SELECT @ProductIDs = @ProductIDs + ProductId + ','
    FROM DAS_DD_ProjProduct dpp
    WHERE dpp.ProjectId = @ProjectID;

    -- Remove the trailing comma
    SET @ProductIDs = LEFT(@ProductIDs, LEN(@ProductIDs) - 1);

    -- Calculate the first date of the month six months ago
    DECLARE @StartDate DATE = DATEADD(MONTH, -6, DATEFROMPARTS(YEAR(@GivenDate), MONTH(@GivenDate), 1));
    -- Calculate the last date of the previous month
    DECLARE @EndDate DATE = EOMONTH(DATEADD(MONTH, -1, @GivenDate));

    -- Split the comma-separated list using a recursive CTE
     ;WITH SplitProductIDs AS (
    SELECT 
        CAST(NULLIF(LEFT(@ProductIDs, CHARINDEX(',', @ProductIDs + ',') - 1), '') AS NVARCHAR) AS ProductID,
        STUFF(@ProductIDs, 1, CHARINDEX(',', @ProductIDs + ','), '') AS RemainingProductIDs
    WHERE
        @ProductIDs IS NOT NULL AND @ProductIDs <> ''
    UNION ALL
    SELECT 
        CAST(NULLIF(LEFT(RemainingProductIDs, CHARINDEX(',', RemainingProductIDs + ',') - 1), '') AS NVARCHAR),
        STUFF(RemainingProductIDs, 1, CHARINDEX(',', RemainingProductIDs + ','), '')
    FROM 
        SplitProductIDs
    WHERE 
        RemainingProductIDs <> ''
	)
    SELECT 
        [ProductID],
        [FiscalYearFromDate],
        [FiscalYearToDate],
        [JanTP],
        [FebTP],
        [MarTP],
        [AprTP],
        [MayTP],
        [JunTP],
        [JulTP],
        [AugTP],
        [SepTP],
        [OctTP],
        [NovTP],
        [DecTP]
    FROM 
        [PharmaCRM].[dbo].[SS_Product_Setup]
    WHERE 
        FiscalYearFromDate <= @EndDate 
        AND FiscalYearToDate >= @StartDate
        AND ProductID IN (SELECT ProductID FROM SplitProductIDs);
END;
GO