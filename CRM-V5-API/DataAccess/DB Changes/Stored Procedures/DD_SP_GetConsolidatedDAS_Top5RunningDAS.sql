SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE DD_SP_GetConsolidatedDAS_Top5RunningDAS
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


-- Step 5: Determine DASProgress and DASOutcome using the input deviation threshold
SELECT TOP 5
    PD.DASId,
    PD.DASCode,
    PD.ProjectId,
    PD.CreatedBy,
    PD.CreatedByRole,
    PD.Team,
    PD.Region,
    PD.District,
    PD.Territory,
    PD.Doctor,
    PD.Speciality,
    PD.Honorarium,
    PD.HonorariumRatio,
    PD.DasDurationStart,
    PD.DasDurationEnd,
    PD.SalesTarget,
    ISNULL(SA.TotalSalesAchieved, 0) AS SalesAchieved,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) < 0 THEN 0
        ELSE DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())
    END AS DurationPassedMonths,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                WHEN (DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                ELSE CAST((DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE()) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
            END
    END AS DurationPassedPercentage,
    CASE 
        WHEN DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) < 0 THEN 0
        ELSE DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate)
    END AS TimeLeftMonths,
    CASE 
        WHEN DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) = 0 THEN 0
        ELSE 
            CASE 
                WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) < 0 THEN 0
                WHEN (DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0 / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate)) > 100 THEN 100
                ELSE CAST((DATEDIFF(MONTH, GETDATE(), PD.DasDurationEndDate) * 100.0) / DATEDIFF(MONTH, PD.DasDurationStartDate, PD.DasDurationEndDate) AS INT)
            END
    END AS TimeLeftPercentage,
    CASE 
        WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
        ELSE 'off-track'
    END AS DASProgress,
    CASE 
        WHEN ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'successful'
        ELSE 'unsuccessful'
    END AS DASOutcome,
	'in-progress' AS DASCompletionStatus
FROM #DASDetailReport PD
LEFT JOIN #DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId
WHERE 
    GETDATE() < PD.DasDurationEndDate -- Only consider in-progress DAS
    AND ABS(ISNULL(SA.TotalSalesAchieved, 0) - DATEDIFF(MONTH, PD.DasDurationStartDate, GETDATE())) <= @DeviationThreshold -- Ensure DAS is on-track
ORDER BY 
    SA.TotalSalesAchieved DESC; -- Order by TotalSalesAchieved to get top successful running DAS
-- Clean up temp tables
DROP TABLE #DASProductAccociation;
DROP TABLE #DASAssocitedProductSales;


END
GO
