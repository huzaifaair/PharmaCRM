
USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.DD_SP_GetDASDetailsForEmail', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASDetailsForEmail
END
GO
CREATE PROCEDURE [dbo].[DD_SP_GetDASDetailsForEmail]
    @DASId INT
AS
BEGIN
  -- Step 1: Create a temporary table for DAS Details
    SELECT P.ProjectId,
        (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId) AS Territory,
        DP.SPO_Name,
        DP.CustomerName,
        DP.CustomerSpeciality,
        ISNULL((SELECT City FROM SS_City WHERE RegionId IN (SELECT RegionId FROM tblTerritoryMasterNew WHERE TerritoryId = DP.TerritoryId)), '-') AS City,
        P.AcademicSpeciality,
        P.Honorarium,
        P.MonthlyInstallments,
        ISNULL(DP.ProjectDuration, '') AS ProjectDuration, 
        FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMMM yyyy') AS TrackingRequest,
        TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
        DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
    INTO #DASDetails
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    WHERE P.DASId = @DASId;

    -- Step 2: Create a temporary table for DAS Product
    CREATE TABLE #DASProduct (
        ProjectId INT,
        ProductId NVARCHAR(50),
		SalesTarget INT
    );

    -- Insert product IDs associated with each project into the temporary table
    INSERT INTO #DASProduct
    SELECT DP.ProjectId, PP.ProductId,  SUM(PP.Value) 
    FROM #DASDetails DP 
    INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
    GROUP BY DP.ProjectId, PP.ProductId;

    -- Step 3: Create a temporary table for DAS Product Sales
    CREATE TABLE #DASProductSales (
        ProjectId INT,
        TotalSalesAchieved DECIMAL(18, 2)
    );

    -- Insert sales data into the temporary table
    INSERT INTO #DASProductSales
    SELECT DP.ProjectId, ISNULL(SUM(S.Rate), 0) AS TotalSalesAchieved
    FROM SS_Vw_Sales S
    INNER JOIN #DASProduct DP ON S.[3S ProductID] = DP.ProductId
    INNER JOIN #DASDetails DAS ON DP.ProjectId = DAS.ProjectId
    WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
    GROUP BY DP.ProjectId;

    -- Step 4: Determine DASProgress and DASOutcome using the input deviation threshold
    SELECT 
        PD.ProjectId,
        PD.Territory,
        PD.SPO_Name,
        PD.CustomerName,
        PD.CustomerSpeciality,
        PD.City,
        PD.AcademicSpeciality,
        PD.Honorarium,
        PD.MonthlyInstallments,
        PD.ProjectDuration,
        PD.TrackingRequest,
        PD.DasDurationStartDate,
        PD.DasDurationEndDate,
		ISNULL(DP.SalesTarget, 0) as SalesTarget,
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
        END AS DurationPassedPercentage  
    FROM 
        #DASDetails PD
    LEFT JOIN #DASProductSales SA ON PD.ProjectId = SA.ProjectId
	INNER JOIN #DASProduct DP ON PD.ProjectId = DP.ProjectId;

    -- Drop temporary tables
    DROP TABLE #DASDetails;
    DROP TABLE #DASProduct;
    DROP TABLE #DASProductSales;
END
