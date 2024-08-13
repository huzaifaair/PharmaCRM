IF OBJECT_ID('dbo.DD_SP_DoctorwiseAnalysisReportGetDoctorDASResults', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DoctorwiseAnalysisReportGetDoctorDASResults
END
GO
CREATE PROCEDURE [dbo].[DD_SP_DoctorwiseAnalysisReportGetDoctorDASResults]
    @DoctorCode INT,
    @TrackingStartDate DATETIMEOFFSET = NULL,
    @TrackingEndDate DATETIMEOFFSET = NULL,
    @DeviationThreshold INT
AS
BEGIN
    -- Create a temporary table to store doctor-wise results
    CREATE TABLE #DoctorwiseResults (
        DASId INT,
        ProjectId INT,
        TeamId INT,
        TeamName NVARCHAR(MAX),
        CustomerCode INT,
        CustomerName NVARCHAR(MAX),
        CustomerSpeciality NVARCHAR(MAX),
        CustomerClass NVARCHAR(MAX),
        CustomerEnlistedDate DATETIME,
        CreatedOn DATETIME,
        DasDurationStartDate DATETIMEOFFSET,
        DasDurationEndDate DATETIMEOFFSET
    );

    -- Insert data into the temporary table
    INSERT INTO #DoctorwiseResults
    SELECT 
        P.DASId,
        P.ProjectId,
        DP.TeamId, 
        (SELECT Name FROM SS_Team WHERE TeamId = DP.TeamId) AS TeamName,
        P.CustomerCode,
        P.CustomerName,
        P.CustomerSpeciality,
        (SELECT Name FROM DAS_Classification WHERE CId IN (SELECT Cid FROM DAS_Doctor WHERE DoctorId = P.CustomerCode)) AS CustomerClass,
        (SELECT EnlistedDate FROM DAS_Doctor WHERE DoctorId = P.CustomerCode) AS CustomerEnlistedDate,
        DP.RequestCreatedOn,
        TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
        DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    WHERE 
        P.CustomerCode = @DoctorCode
        AND (@TrackingStartDate IS NULL OR DP.RequestCreatedOn >= @TrackingStartDate)
        AND (@TrackingEndDate IS NULL OR DP.RequestCreatedOn <= @TrackingEndDate)
    GROUP BY 
        DP.TeamId, P.TerritoryId, P.DASId, P.MonthlyInstallments, P.Honorarium, DP.TrackingRequest, P.NoofMonths, P.ProjectId, DP.RequestCreatedOn, P.CustomerCode, P.CustomerName, P.CustomerSpeciality
    ORDER BY DP.RequestCreatedOn DESC;

    -- Create a temporary table to store product associations
    CREATE TABLE #DoctorAssocitedDASProduct (
        ProjectId INT,
        ProductId NVARCHAR(50)
    );

    -- Insert product IDs associated with each project into the temporary table
    INSERT INTO #DoctorAssocitedDASProduct
    SELECT DP.ProjectId, PP.ProductId
    FROM #DoctorwiseResults DP
    INNER JOIN DAS_DD_ProjProduct PP ON DP.ProjectId = PP.ProjectId
    GROUP BY DP.ProjectId, PP.ProductId;

    -- Create a temporary table to store product sales
    CREATE TABLE #DoctorAssocitedDASProductSales (
        ProjectId INT,
        Sales DECIMAL(18, 2)
    );

    -- Insert sales data into the temporary table
    INSERT INTO #DoctorAssocitedDASProductSales
    SELECT DP.ProjectId, SUM(S.Rate) AS Sales
    FROM SS_Vw_Sales S
    INNER JOIN #DoctorAssocitedDASProduct DP ON S.[3S ProductID] = DP.ProductId
    INNER JOIN #DoctorwiseResults DAS ON DP.ProjectId = DAS.ProjectId
    WHERE S.InvoiceDate BETWEEN DAS.DasDurationStartDate AND DAS.DasDurationEndDate
    GROUP BY DP.ProjectId;

    -- Select results with additional calculations
    SELECT TOP 1
        P.*,
        CASE 
            WHEN ABS(ISNULL(SA.Sales, 0) - DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'on-track'
            ELSE 'off-track'
        END AS DASProgress,
        CASE 
            WHEN ABS(ISNULL(SA.Sales, 0) - DATEDIFF(MONTH, P.DasDurationStartDate, GETDATE())) <= @DeviationThreshold THEN 'Successful'
            ELSE 'Failed'
        END AS DASOutcome,
        CASE
            WHEN GETDATE() >= P.DasDurationEndDate THEN 'Completed'
            ELSE 'In-Progress'
        END AS DASCompletionStatus,
        CASE 
            WHEN (SELECT COUNT(*) FROM DAS_DD_ProjTeams WHERE FK_DAS_DD_ProjectId = P.ProjectId) = 0 THEN CAST(0 AS BIT)
            ELSE CAST(1 AS BIT)
        END AS IsSingleTeam
    FROM #DoctorwiseResults P
    LEFT JOIN #DoctorAssocitedDASProductSales SA ON P.ProjectId = SA.ProjectId;

    -- Drop the temporary tables once done
    DROP TABLE #DoctorAssocitedDASProduct;
    DROP TABLE #DoctorAssocitedDASProductSales;
    DROP TABLE #DoctorwiseResults;
END;
