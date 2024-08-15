IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness
END
GO
CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness 
	@DoctorCode INT,
    @DASCompletionStatus INT
AS
BEGIN


DECLARE @StartDateTime DATETIME = NULL


Select top 1 @StartDateTime = TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') from DAS_DD_Project P
INNER JOIN DAS_DD_DASProject DP ON  P.ProjectId = DP.ProjectId
Where DP.CustomerCode = @DoctorCode
 AND (
      (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')))
      OR (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')))
  )
Order By RequestCreatedOn DESC
-- Step 1: Create DASData Temporary Table
SELECT 
    DP.DASId,
    DP.ProjectId,
    P.TeamId,
    T.Name AS TeamName,
    TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
    DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
INTO #DASData
FROM DAS_DD_DASProject DP
INNER JOIN DAS_DD_Project P ON P.ProjectId = DP.ProjectId
INNER JOIN SS_Team T ON T.TeamId = P.TeamId
WHERE P.CustomerCode = @DoctorCode
  AND (
      (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')))
      OR (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')))
  );

-- Step 2: Create TeamProducts Temporary Table
SELECT 
    T.TeamId, 
    EPA.ProductId
INTO #TeamProducts
FROM #DASData T
INNER JOIN SS_Employee_Product_AssociationNew EPA ON T.TeamId = EPA.TeamId;

-- Step 3: Create ProjProducts Temporary Table
SELECT 
    DP.ProjectId, 
    PP.ProductId
INTO #ProjProducts
FROM DAS_DD_DASProject DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
WHERE DP.ProjectId IN (SELECT ProjectId FROM DAS_DD_Project WHERE CustomerCode = @DoctorCode);


Select * into #SalesOverall  from SS_Vw_Sales as S WHERE S.InvoiceDate BETWEEN @StartDateTime AND GETDATE()
-- Step 4: Combine Products and Calculate Sales
SELECT 
    T.TeamId, 
    SUM(S.Rate) AS TotalSales
INTO #ProductSales
FROM #SalesOverall S
INNER JOIN (
    SELECT TeamId, ProductId FROM #TeamProducts
    UNION ALL
    SELECT T.TeamId, PP.ProductId 
    FROM #ProjProducts PP
    INNER JOIN #DASData T ON PP.ProjectId = T.ProjectId
) CP ON S.[3S ProductID] = CP.ProductId
INNER JOIN #DASData T ON CP.TeamId = T.TeamId
WHERE S.InvoiceDate BETWEEN T.DasDurationStartDate AND GETDATE()
GROUP BY T.TeamId;

-- Step 5: Calculate Total Business
WITH TotalBusinessCTE AS (
    SELECT SUM(TotalSales) AS TotalBusiness
    FROM #ProductSales
),
TeamBusinessCTE AS (
    SELECT 
        T.TeamName, 
        SUM(PS.TotalSales) AS TeamTotalBusiness,
        (SUM(PS.TotalSales) * 100.0 / TB.TotalBusiness) AS BusinessPercentage
    FROM #DASData T
    LEFT JOIN #ProductSales PS ON T.TeamId = PS.TeamId
    CROSS JOIN TotalBusinessCTE TB
    GROUP BY T.TeamName, TB.TotalBusiness
)
-- Normalize Business Percentages
SELECT 
    TeamName, 
    TeamTotalBusiness, 
    (BusinessPercentage * 100.0 / SUM(BusinessPercentage) OVER ()) AS BusinessPercentage
FROM TeamBusinessCTE;

-- Drop Temporary Tables
DROP TABLE #DASData;
DROP TABLE #TeamProducts;
DROP TABLE #ProjProducts;
DROP TABLE #SalesOverall;
DROP TABLE #ProductSales;

END
GO
