SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_DASOutcome
	@DeviationThreshold INT
AS
BEGIN
-- Create temporary table for product associations
CREATE TABLE #DASProductAccociation (
    ProjectId INT,
    ProductId NVARCHAR(50)
);
INSERT INTO #DASProductAccociation
SELECT DP.ProjectId, PP.ProductId
FROM #DASDetailReport DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
Group By DP.ProjectId, PP.ProductId;

-- Create temporary table for product sales
CREATE TABLE #DASAssocitedProductSales (
    ProjectId INT,
    TotalSalesAchieved DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #DASAssocitedProductSales
SELECT DP.ProjectId, SUM(S.Rate) AS TotalSalesAchieved
FROM #TempSalesReportTable S
INNER JOIN #DASProductAccociation DP ON S.[3S ProductID] = DP.ProductId
INNER JOIN #DASDetailReport DAS ON DP.ProjectId = DAS.ProjectId
WHERE (S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate)
	
GROUP BY DP.ProjectId;


-- Calculate counts and percentages of completed, successful, and failed DAS
WITH CompletedDAS AS (
    SELECT
        PD.DASId,
        CASE 
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
            ELSE 'unsuccessful'
        END AS DASOutcome
    FROM 
        #DASDetailReport PD
   LEFT JOIN #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId
    WHERE 
        GETDATE() >= PD.DasDurationEndDate -- Only consider completed DAS
)
SELECT
     COUNT(*) AS TotalCompletedDAS,
    SUM(CASE WHEN DASOutcome = 'successful' THEN 1 ELSE 0 END) AS SuccessfulDASCount,
    SUM(CASE WHEN DASOutcome = 'unsuccessful' THEN 1 ELSE 0 END) AS UnsuccessfulDASCount,
    ROUND(
        LEAST(
            SUM(CASE WHEN DASOutcome = 'successful' THEN 1 ELSE 0 END) * 100.0 / COUNT(*),
            100
        ),
        2
    ) AS SuccessfulDASPercentage,
    ROUND(
        LEAST(
            SUM(CASE WHEN DASOutcome = 'unsuccessful' THEN 1 ELSE 0 END) * 100.0 / COUNT(*),
            100 - ROUND(
                LEAST(
                    SUM(CASE WHEN DASOutcome = 'successful' THEN 1 ELSE 0 END) * 100.0 / COUNT(*),
                    100
                ),
                2
            )
        ),
        2
    ) AS UnsuccessfulDASPercentage
FROM
    CompletedDAS;

-- Clean up temp tables
DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;


END
GO
