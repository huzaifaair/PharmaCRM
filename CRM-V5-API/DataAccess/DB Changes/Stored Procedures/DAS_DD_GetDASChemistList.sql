IF OBJECT_ID('dbo.DAS_DD_GetDASChemistList', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_GetDASChemistList
END
GO

CREATE PROCEDURE DAS_DD_GetDASChemistList
AS
BEGIN
    -- Define the CTE for Brick data
    WITH BrickData AS (
        SELECT 
            PM.ProjectId,
            B.BrickID,
            B.Brick
        FROM DAS_DD_ProjMedical AS PM
        LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
        LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID
    ),
    ProjectDetails AS (
        SELECT 
            P.DASId,  
           (Select Name from vEmployeeAll Where EmpId =  DP.CreatedBy) as CreatedBy,
            DP.RequestCreatedOn, 
            E.Active, 
            DP.UserRole, 
            (SELECT Name FROM SS_Team WHERE TeamId = COALESCE(P.TeamId, DP.TeamId))  AS EffectiveTeamId,
            DP.CustomerName,
            DP.CustomerCity,
            P.ProjectId,
            P.AcademicSpeciality,
            P.Honorarium,
            DP.ProjectDuration,
            DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE()) AS DurationPassed,
            DP.TrackingRequest,
            P.ClosingReason,
            P.TerritoryId,
            DP.CustomerCode,
            (SELECT Name FROM SS_Team WHERE TeamId = COALESCE(P.TeamId, DP.TeamId)) AS Team,
            (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) AS Salestarget,
            (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) AS Territory,
            (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn,
            (Select Name from vEmployeeAll Where EmpId =(  SELECT TOP 1 AddedBy FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC)) AS AddedBy,
			( SELECT TOP 1 AddedOn FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC) AS AddedOn
        FROM DAS_DD_DASProject AS P 
        LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId 
        LEFT JOIN vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
    )
    
    -- Main query
    SELECT 
        PD.DASId,  
        PD.CreatedBy,
        PD.RequestCreatedOn, 
        PD.Active, 
        PD.UserRole, 
        PD.Team,
        PD.CustomerName,
        PD.CustomerCity,
        STUFF((
            SELECT ', ' + B.Brick
            FROM BrickData AS B
            WHERE B.ProjectId = PD.ProjectId
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
        STUFF((
           SELECT ', ' + P.Product 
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
		PD.AddedOn
    FROM ProjectDetails AS PD
    WHERE PD.ProjectDuration > PD.DurationPassed
    GROUP BY 
        PD.DASId,  
        PD.ProjectId,
        PD.CreatedBy,
        PD.RequestCreatedOn, 
        PD.Active, 
        PD.UserRole, 
        PD.Team,
        PD.CustomerName,
        PD.CustomerCity, 
        PD.EffectiveTeamId,
        PD.AcademicSpeciality,
        PD.Honorarium, 
        PD.ProjectDuration,
        PD.DurationPassed,
        PD.TrackingRequest,
        PD.ClosingReason, 
        PD.TerritoryId,
        PD.CustomerCode,
        PD.ApprovedOn,
		PD.Salestarget,
		PD.Territory,
        PD.AddedBy, PD.AddedOn;
END;
GO
