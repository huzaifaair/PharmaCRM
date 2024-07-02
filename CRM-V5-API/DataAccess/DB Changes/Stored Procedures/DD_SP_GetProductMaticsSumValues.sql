IF OBJECT_ID('dbo.DD_SP_GetProductMaticsSumValues', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProductMaticsSumValues
END
GO

CREATE PROCEDURE DD_SP_GetProductMaticsSumValues
    @ProjectId INT
AS
BEGIN
-- Create and populate the temporary table with necessary indexes
SELECT 
    CAST(Proj.RequestCreatedOn AS DATE) AS RequestCreatedOnDate, 
    CAST(GETDATE() AS DATE) AS CurrentDate, 
    Proj.ProjectDuration, 
    prod.ProductId, 
    prod.Value AS PlannedRate
INTO #ProductsDetails
FROM DAS_DD_Project AS Proj
INNER JOIN DAS_DD_ProjProduct AS prod 
    ON Proj.ProjectId = prod.ProjectId
WHERE Proj.ProjectId =  @ProjectId;

-- Create indexes on temporary table for faster join and filter operations
CREATE INDEX idx_ProductId ON #ProductsDetails (ProductId);
CREATE INDEX idx_RequestCreatedOnDate ON #ProductsDetails (RequestCreatedOnDate, CurrentDate);

-- Filter Ss_vw_sales early to reduce the data processed
WITH FilteredSales AS (
    SELECT 
        s.InvoiceDate,
        s.[3S ProductID],
        s.Rate
    FROM Ss_vw_sales AS s
    INNER JOIN #ProductsDetails AS pd 
        ON s.[3S ProductID] = pd.ProductId
    WHERE s.InvoiceDate BETWEEN pd.RequestCreatedOnDate AND pd.CurrentDate
)
SELECT 
    DATEPART(YEAR, fs.InvoiceDate) AS InvoiceYear,
    FORMAT(fs.InvoiceDate, 'MMM') AS InvoiceMonth,
    SUM(fs.Rate) AS ActualRate,
    pd.PlannedRate,
    DATEDIFF(month, pd.RequestCreatedOnDate, pd.CurrentDate) AS DurationInMonths
FROM FilteredSales AS fs
INNER JOIN #ProductsDetails AS pd 
    ON fs.[3S ProductID] = pd.ProductId
GROUP BY 
    DATEPART(YEAR, fs.InvoiceDate),
    fs.InvoiceDate,
    pd.RequestCreatedOnDate, 
    pd.CurrentDate,
    pd.PlannedRate
ORDER BY 
    InvoiceYear, 
    InvoiceMonth;

-- Drop the temporary table
DROP TABLE #ProductsDetails;

END
