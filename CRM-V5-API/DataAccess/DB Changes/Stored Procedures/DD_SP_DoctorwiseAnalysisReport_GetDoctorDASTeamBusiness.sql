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
	-- Create temporary table
CREATE TABLE #DoctorAssocitedDASTeams (
    DASId INT,
    ProjectId INT,
    TeamId INT,
	TeamName NVARCHAR(MAX),
    DasDurationStartDate DATETIMEOFFSET,
	DasDurationEndDate DATETIMEOFFSET
);

-- Insert data into temporary table
INSERT INTO #DoctorAssocitedDASTeams
SELECT	DP.DASId,DP.ProjectId, P.TeamId, T.Name,
TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
FROM DAS_DD_DASProject DP
INNER JOIN DAS_DD_Project P ON P.ProjectId = DP.ProjectId
INNER JOIN SS_Team T ON T.TeamId = P.TeamId
WHERE P.CustomerCode = @DoctorCode
 AND 
    (
        (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --running
        OR 
        (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --completed
    );


-- Create temporary table for team products
CREATE TABLE #TeamProducts (
    TeamId INT,
    ProductId NVARCHAR(MAX)
);

-- Insert data into temporary table for team products
INSERT INTO #TeamProducts
SELECT T.TeamId, EPA.ProductId
FROM #DoctorAssocitedDASTeams T
INNER JOIN SS_Employee_Product_AssociationNew EPA ON T.TeamId = EPA.TeamId;

-- Create temporary table for project products
CREATE TABLE #ProjProducts (
    ProjectId INT,
    ProductId NVARCHAR(MAX)
);

-- Insert data into temporary table for project products
INSERT INTO #ProjProducts
SELECT DP.ProjectId, PP.ProductId
FROM DAS_DD_DASProject DP
INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
WHERE DP.ProjectId IN (SELECT P.ProjectId FROM DAS_DD_Project P WHERE P.CustomerCode = @DoctorCode);
-- Create temporary table for product sales
CREATE TABLE #ProductSales (
    TeamId INT,
    TotalSales DECIMAL(18, 2)
);

-- Insert sales data into the temporary table
INSERT INTO #ProductSales
SELECT T.TeamId, SUM(S.Rate) AS TotalSales
FROM SS_Vw_Sales S
INNER JOIN (
    SELECT TeamId, ProductId FROM #TeamProducts
    UNION ALL
    SELECT T.TeamId, PP.ProductId 
    FROM #ProjProducts PP
    INNER JOIN #DoctorAssocitedDASTeams T ON PP.ProjectId = T.ProjectId
) TP ON S.[3S ProductID] = TP.ProductId
INNER JOIN #DoctorAssocitedDASTeams T ON TP.TeamId = T.TeamId
WHERE S.InvoiceDate BETWEEN T.DasDurationStartDate AND T.DasDurationEndDate
GROUP BY T.TeamId;

-- Calculate the total business for all teams
WITH TotalBusinessCTE AS (
    SELECT SUM(PS.TotalSales) AS TotalBusiness
    FROM #ProductSales PS
),
-- Calculate each team's total business and their percentage of the total business
TeamBusinessCTE AS (
    SELECT 
        T.TeamName, 
        SUM(PS.TotalSales) AS TeamTotalBusiness,
        (SUM(PS.TotalSales) * 100.0 / (SELECT TotalBusiness FROM TotalBusinessCTE)) AS BusinessPercentage
    FROM #DoctorAssocitedDASTeams T
    LEFT JOIN #ProductSales PS ON T.TeamId = PS.TeamId
    GROUP BY T.TeamName
)
-- Select the final results
SELECT TeamName, TeamTotalBusiness, BusinessPercentage
FROM TeamBusinessCTE;

-- Drop the temporary tables
DROP TABLE #DoctorAssocitedDASTeams;
DROP TABLE #TeamProducts;
DROP TABLE #ProjProducts;
DROP TABLE #ProductSales;
END
GO
