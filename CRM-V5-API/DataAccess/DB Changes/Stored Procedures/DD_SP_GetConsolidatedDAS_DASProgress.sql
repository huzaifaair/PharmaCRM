SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_DASProgress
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


-- Calculate counts and percentages of running, on-track, and off-track DAS
WITH RunningDAS AS (
    SELECT
        PD.DASId,
        CASE 
            WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
            ELSE 'off-track'
        END AS DASProgress
    FROM 
        #DASDetailReport PD
  LEFT JOIN #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId
    WHERE 
        GETDATE() < PD.DasDurationEndDate -- Only consider running DAS
)
SELECT
    COUNT(*) AS TotalRunningDAS,
    SUM(CASE WHEN DASProgress = 'on-track' THEN 1 ELSE 0 END) AS OnTrackDASCount,
    SUM(CASE WHEN DASProgress = 'off-track' THEN 1 ELSE 0 END) AS OffTrackDASCount,
    ROUND(SUM(CASE WHEN DASProgress = 'on-track' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS OnTrackDASPercentage,
    ROUND(SUM(CASE WHEN DASProgress = 'off-track' THEN 1 ELSE 0 END) * 100.0 / COUNT(*), 2) AS OffTrackDASPercentage
FROM
    RunningDAS;

-- Clean up temp tables
DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;
END
GO
