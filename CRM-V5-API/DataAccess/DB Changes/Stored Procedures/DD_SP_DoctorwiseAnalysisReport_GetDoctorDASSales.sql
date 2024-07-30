IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales
END
GO

-- Create the stored procedure
CREATE PROCEDURE DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales
    @DoctorCode INT,
    @DASCompletionStatus INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Create temporary table #DoctorAssocitedDASSales
    CREATE TABLE #DoctorAssocitedDASSales (
        DASId INT,
        ProjectId INT,
        DasDurationStartDate DATETIMEOFFSET,
        DasDurationEndDate DATETIMEOFFSET,
        SalesTarget DECIMAL(18, 2)
    );

    -- Insert data into #DoctorAssocitedDASSales
    INSERT INTO #DoctorAssocitedDASSales
    SELECT
        DP.DASId,
        DP.ProjectId,
        TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
        DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate,
        (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = P.ProjectId) AS SalesTarget
    FROM DAS_DD_DASProject DP
    INNER JOIN DAS_DD_Project P ON P.ProjectId = DP.ProjectId
    WHERE P.CustomerCode = @DoctorCode
    AND
    (
        (@DASCompletionStatus = 1 AND GETDATE() <= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --running
        OR
        (@DASCompletionStatus = 2 AND GETDATE() >= DATEADD(MONTH, DP.NoofMonths, TRY_PARSE(LEFT(P.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'))) --completed
    );

    -- Create temporary table #DoctorAssocitedDASProduct
    CREATE TABLE #DoctorAssocitedDASProduct (
        ProjectId INT,
        ProductId NVARCHAR(50)
    );

    -- Insert product IDs associated with each project into the temporary table
    INSERT INTO #DoctorAssocitedDASProduct
    SELECT DP.ProjectId, PP.ProductId
    FROM #DoctorAssocitedDASSales DP
    INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
    GROUP BY DP.ProjectId, PP.ProductId;

    -- Create temporary table #DoctorAssocitedDASProductSales
    CREATE TABLE #DoctorAssocitedDASProductSales (
        ProjectId INT,
        Sales DECIMAL(18, 2)
    );

    -- Insert sales data into the temporary table
    INSERT INTO #DoctorAssocitedDASProductSales
    SELECT DP.ProjectId, SUM(S.Rate) AS Sales
    FROM SS_Vw_Sales S
    INNER JOIN #DoctorAssocitedDASProduct DP ON S.[3S ProductID] = DP.ProductId
    INNER JOIN #DoctorAssocitedDASSales DAS ON DP.ProjectId = DAS.ProjectId
    WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
    GROUP BY DP.ProjectId;

    -- Select the combined results
    SELECT 
        FORMAT(DAS.DasDurationStartDate, 'MMM') AS Month,
        YEAR(DAS.DasDurationStartDate) AS Year,
        SUM(DAS.SalesTarget) AS Planned,
        SUM(DPS.Sales) AS Actual
    FROM #DoctorAssocitedDASSales DAS
    LEFT JOIN #DoctorAssocitedDASProductSales DPS ON DAS.ProjectId = DPS.ProjectId
    GROUP BY FORMAT(DAS.DasDurationStartDate, 'MMM'), YEAR(DAS.DasDurationStartDate);

    -- Drop the temporary tables
    DROP TABLE #DoctorAssocitedDASSales;
    DROP TABLE #DoctorAssocitedDASProduct;
    DROP TABLE #DoctorAssocitedDASProductSales;

END;
