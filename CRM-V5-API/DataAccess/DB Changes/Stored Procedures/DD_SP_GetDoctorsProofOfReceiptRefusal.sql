IF OBJECT_ID('dbo.DD_SP_GetDoctorsProofOfReceiptRefusal', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDoctorsProofOfReceiptRefusal
END
GO

CREATE PROCEDURE DD_SP_GetDoctorsProofOfReceiptRefusal
@TeamId nvarchar(max) = null
AS
BEGIN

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
        P.DASId,P.DASCode,
        (SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy, 
        (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn,
        P.Honorarium, 
        DP.CustomerName, 
        DP.CustomerSpeciality,
        STUFF((
            SELECT ', ' + B.Brick
            FROM BrickData AS B
            WHERE B.ProjectId = P.ProjectId
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
        DP.CustomerCity,
        (C.PersonName + ' (' + C.Designation + ') ') AS ResponsibleIndividualforProofofReceipt,
        C.Refusal,
        (SELECT Name FROM vEmployeeAll WHERE EmpId = C.AcknowledgedBy) AS AcknowledgedBy, 
        C.AcknowledgedOn,
        CASE 
            WHEN P.MonthlyInstallments > 1 THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsMultiple,
        ROW_NUMBER() OVER (PARTITION BY P.DASId ORDER BY (SELECT NULL)) AS RowNum
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
	 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
	INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
	WHERE  (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
)
SELECT 
    DASId,DASCode, CreatedBy, ApprovedOn, Honorarium, CustomerName, CustomerSpeciality,
    Brick, CustomerCity, ResponsibleIndividualforProofofReceipt, Refusal,
    AcknowledgedBy, AcknowledgedOn, IsMultiple
FROM ProjectDetails
WHERE 
    Refusal IS NOT NULL 
    AND Refusal <> '' 
    AND (IsMultiple = 0 OR (IsMultiple = 1 AND AcknowledgedBy IS NULL AND RowNum = 1))
	AND AcknowledgedBy IS NULL
END
GO

