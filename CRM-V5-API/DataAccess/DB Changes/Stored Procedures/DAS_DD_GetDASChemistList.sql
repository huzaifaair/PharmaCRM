IF OBJECT_ID('dbo.DAS_DD_GetDASChemistList', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_GetDASChemistList
END
GO

CREATE PROCEDURE DAS_DD_GetDASChemistList
	@TeamId nvarchar(max) = null
AS
BEGIN

-- Declare variables to store minimum and maximum DAS dates
DECLARE @MinDasStartDate DATETIME;
DECLARE @MaxDasEndDate DATETIME;

    -- Define the CTE for Brick data
   
        SELECT 
            PM.ProjectId,
            B.BrickID,
            B.Brick
		INTO #BrickData
        FROM DAS_DD_ProjMedical AS PM
        LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
        LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID
   
    
        SELECT 
            P.DASId, P.DASCode, 
           (Select Name from vEmployeeAll Where EmpId =  DP.CreatedBy) as CreatedBy,
            DP.RequestCreatedOn, 
            E.Active, 
            DP.UserRole, 
            COALESCE(P.TeamId, DP.TeamId)  AS EffectiveTeamId,
            DP.CustomerName,
            DP.CustomerCity,
            P.ProjectId,
            P.AcademicSpeciality,
            P.Honorarium,
            DP.ProjectDuration,
            DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE()) AS DurationPassed,
            FORMAT(TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US'), 'MMMM yyyy') as TrackingRequest,
            P.ClosingReason,
            P.TerritoryId,
            DP.CustomerCode,
            (SELECT Name FROM SS_Team WHERE TeamId = COALESCE(P.TeamId, DP.TeamId)) AS Team,
            (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) AS Salestarget,
            (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) AS Territory,
            (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn,
            (Select Name from vEmployeeAll Where EmpId =(  SELECT TOP 1 AddedBy FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC)) AS AddedBy,
			( SELECT TOP 1 AddedOn FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC) AS AddedOn,
			TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US') AS DasDurationStartDate,
			DATEADD(MONTH, P.NoofMonths, TRY_PARSE(LEFT(DP.TrackingRequest, 23) AS DATETIMEOFFSET USING 'en-US')) AS DasDurationEndDate
        INTO #ProjectDetails
		FROM DAS_DD_DASProject AS P 
        LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId 
        LEFT JOIN vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
		INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
		INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
		Where (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
SELECT 
    @MinDasStartDate = MIN(DasDurationStartDate), 
    @MaxDasEndDate = MAX(DasDurationEndDate)
FROM #ProjectDetails; 

WITH TempSales AS (
    SELECT *
    FROM SS_Vw_Sales
    WHERE InvoiceDate BETWEEN @MinDasStartDate AND @MaxDasEndDate
      AND InvoiceDate < GETDATE()
),
DASProductAccociation AS (
    SELECT DP.ProjectId, PP.ProductId
    FROM DAS_DD_DASProject AS DP
    LEFT JOIN DAS_DD_ProjProduct AS PP ON DP.ProjectId = PP.ProjectId
    GROUP BY DP.ProjectId, PP.ProductId
),
DASAssocitedProductSales AS (
    SELECT DP.ProjectId, SUM(S.Rate) AS TotalSalesAchieved
    FROM TempSales S
    INNER JOIN DASProductAccociation DP ON S.[3S ProductID] = DP.ProductId
    GROUP BY DP.ProjectId
) 
    -- Main query
    SELECT 
        PD.DASId, PD.DASCode,  
        PD.CreatedBy,
        PD.RequestCreatedOn, 
        PD.Active, 
        PD.UserRole, 
		PD.EffectiveTeamId,
        PD.Team,
        PD.CustomerName,
        PD.CustomerCity,
        STUFF((
            SELECT DISTINCT ', ' + B.Brick
            FROM #BrickData AS B
            WHERE B.ProjectId = PD.ProjectId
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
        STUFF((
           SELECT DISTINCT ', ' + P.Product 
           FROM DAS_DD_ProjProduct AS B
           INNER JOIN SS_Product_Setup AS P ON B.ProductId = P.ProductID
           WHERE B.ProjectId = PD.ProjectId
           FOR XML PATH(''), TYPE
       ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Products,
        PD.AcademicSpeciality,
        PD.Honorarium,
        PD.Salestarget,
        PD.ProjectDuration,
        PD.DurationPassed,
        PD.TrackingRequest,
        PD.ClosingReason,
        PD.Territory,
        PD.CustomerCode,
        PD.ApprovedOn,
        PD.AddedBy,
		PD.AddedOn,SA.TotalSalesAchieved
    FROM #ProjectDetails AS PD
	LEFT JOIN DASAssocitedProductSales SA ON PD.ProjectId = SA.ProjectId
    WHERE PD.ProjectDuration > PD.DurationPassed
    GROUP BY 
        PD.DASId ,PD.DASCode, PD.ProjectId, PD.CreatedBy, PD.RequestCreatedOn, PD.Active, PD.UserRole, PD.EffectiveTeamId,
        PD.Team, PD.CustomerName, PD.CustomerCity, PD.AcademicSpeciality, PD.Honorarium, PD.ProjectDuration,
        PD.DurationPassed, PD.TrackingRequest, PD.ClosingReason, PD.TerritoryId, PD.CustomerCode, PD.ApprovedOn,
		PD.Salestarget, PD.Territory, PD.AddedBy, PD.AddedOn,SA.TotalSalesAchieved;
	DROP TABLE #ProjectDetails
	DROP TABLE #BrickData
END;
GO
