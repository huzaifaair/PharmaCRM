IF OBJECT_ID('dbo.DD_SP_GetDASTeamDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASTeamDetails
END
GO
CREATE PROCEDURE DD_SP_GetDASTeamDetails
    @TeamId INT = NULL,
    @Year INT = NULL
AS
BEGIN
IF OBJECT_ID('tempdb..#AssocitedDASProduct') IS NOT NULL
    DROP TABLE #AssocitedDASProduct;

IF OBJECT_ID('tempdb..#AssocitedDASProductSales') IS NOT NULL
    DROP TABLE #AssocitedDASProductSales;

IF OBJECT_ID('tempdb..#Results') IS NOT NULL
    DROP TABLE Results;

   CREATE TABLE Results (
    DASId INT,
    ProjectId INT,
    TeamId INT,
    TeamName NVARCHAR(MAX),
    Honorarium DECIMAL(18, 2),
    DasDuration NVARCHAR(MAX),
    TrackingRequest NVARCHAR(MAX),
    PlannedBusiness DECIMAL(18, 2),
    DasDurationStartDate DATETIMEOFFSET,
    DasDurationEndDate DATETIMEOFFSET
);

INSERT INTO Results
SELECT 
    P.DASId,
    P.ProjectId,
    DP.TeamId, 
    (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId) AS TeamName,
    P.Honorarium,
    DP.ProjectDuration AS DasDuration,
    DP.TrackingRequest,
    ((SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) * P.MonthlyInstallments) AS PlannedBusiness,
    TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
    DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
WHERE 
    (@TeamId IS NULL OR DP.TeamId = @TeamId) AND
    (@Year IS NULL OR YEAR(DP.RequestCreatedOn) = @Year)
GROUP BY 
    DP.TeamId, P.DASId, P.MonthlyInstallments, P.Honorarium, DP.TrackingRequest, P.NoofMonths, P.ProjectId, DP.TrackingRequest, DP.ProjectDuration;

-- Create temporary table for product associations
CREATE TABLE #AssocitedDASProduct (
    ProjectId INT,
    ProductId NVARCHAR(50)
);

-- Insert product IDs associated with each project into the temporary table
INSERT INTO #AssocitedDASProduct
SELECT DP.ProjectId, PP.ProductId
FROM Results DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
GROUP BY DP.ProjectId, PP.ProductId;

-- Create temporary table for product sales
CREATE TABLE #AssocitedDASProductSales (
    ProjectId INT,
    Sales DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #AssocitedDASProductSales
SELECT DP.ProjectId, SUM(S.Rate) AS Sales
FROM SS_Vw_Sales S
INNER JOIN #AssocitedDASProduct DP ON S.[3S ProductID] = DP.ProductId
INNER JOIN Results DAS ON DP.ProjectId = DAS.ProjectId
WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
GROUP BY DP.ProjectId;

-- Step 4: Select results with additional calculations
SELECT 
    P.*,
    SA.Sales AS SalesAchieved,
    CASE
        WHEN P.PlannedBusiness > 0 THEN 
            CASE
                WHEN (SA.Sales / P.PlannedBusiness) * 100 > 100 THEN 100
                ELSE (SA.Sales / P.PlannedBusiness) * 100
            END
        ELSE 0
    END AS SalesAchievedPercentage,
    CASE 
        WHEN DATEDIFF(MONTH, P.DasDurationStartDate, P.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN (DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, P.DasDurationStartDate, P.DasDurationEndDate)) < 0 THEN 0
                WHEN (DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, P.DasDurationStartDate, P.DasDurationEndDate)) > 100 THEN 100
                ELSE CAST((DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE()) * 100.0) / DATEDIFF(MONTH, P.DasDurationStartDate, P.DasDurationEndDate) AS INT)
            END
    END AS DasDurationPassedPercent
FROM Results P
LEFT JOIN #AssocitedDASProductSales SA ON P.ProjectId = SA.ProjectId;

-- Step 5: Drop the temporary tables and the results table once done
DROP TABLE #AssocitedDASProduct;
DROP TABLE #AssocitedDASProductSales;
DROP TABLE Results;
END
GO
