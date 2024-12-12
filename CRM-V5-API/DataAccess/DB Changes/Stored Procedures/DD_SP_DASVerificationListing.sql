IF OBJECT_ID('dbo.DD_SP_DASVerificationListing', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DASVerificationListing
END
GO
CREATE PROCEDURE DD_SP_DASVerificationListing
	@LastRole NVARCHAR(50),
	@TeamId nvarchar(max) = null
AS
BEGIN

;WITH LatestPOR AS (
    SELECT 
        DAS_ID,
        EmpId,
        UploadConsent,
        UploadedOn,
        ROW_NUMBER() OVER (PARTITION BY DAS_ID ORDER BY UploadedOn DESC) AS RowNum
    FROM DAS_DD_InsertProofOfReceipt
)
SELECT 
    P.DASId,P.DASCode,
    P.IsDASClosed AS IsDasClosed,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
    DP.RequestCreatedOn AS CreatedOn,
    DP.CustomerName,
    DP.CustomerCity, 
    (SELECT 
    CASE 
        WHEN COUNT(Brick) = 0 OR COUNT(Brick) < COUNT(*) THEN NULL
        ELSE CAST(STRING_AGG(Brick, ', ') AS VARCHAR(MAX))
    END AS Bricks
		FROM DAS_DD_ProjMedical AS PM 
	WHERE PM.ProjectId = DP.ProjectId AND Brick IS NOT NULL AND Brick <> '') AS Brick,
    P.AcademicSpeciality,
    P.Honorarium, 
    DP.TeamId,
    (select Name from SS_Team Where TeamId = DP.TeamId) as Team,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SPO' AND Code = P.DASId AND FormId = 2)) AS SPO,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'DSM' AND Code = P.DASId AND FormId = 2)) AS DSM,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SM' AND Code = P.DASId AND FormId = 2)) AS SM,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'BUH' AND Code = P.DASId AND FormId = 2)) AS BUH,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamHead' AND Code = P.DASId AND FormId = 2)) AS TeamHead,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamDirector' AND Code = P.DASId AND FormId = 2)) AS TeamDirector,
    (CONVERT(VARCHAR(10),(select count(*) UploadConset from DAS_DD_InsertProofOfReceipt where DAS_ID = P.DASId)) +' /'+  CONVERT(VARCHAR(10), p.NoofMonths ))as UploadConsent,
	(SELECT Name FROM vEmployeeAll WHERE EmpId = LatestPOR.EmpId ) AS uploadedBy,
    LatestPOR.UploadedOn, 
	( 
    CONVERT(VARCHAR(10), (select count(*) 
                          from DAS_DD_InsertProofOfReceipt 
                          where DAS_ID = P.DASId 
                           AND UploadConsent IS NOT NULL)) 
    + ' /' 
    + CONVERT(VARCHAR(10), p.NoofMonths) 
	) as digitalSignature,
    DV.VerificationDoneon, 
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DV.VerificationDoneby) AS VerificationDoneby, 
    DV.VerficationOutcome, 
    DV.VerfierRemark, 
    DV.NotToBeVerified,
    (SELECT TOP 1 DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Code = P.DASId AND EmpRole = @LastRole AND Status = 3 AND FormId = 2) AS DasApprovedDate,
    (SELECT COUNT(UploadConsent) FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = P.DASId AND Refusal IS NULL) AS UploadConsentCount
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    LEFT JOIN LatestPOR ON LatestPOR.DAS_ID = P.DASId AND LatestPOR.RowNum = 1
    LEFT JOIN DAS_DD_DASVerificationTable AS DV ON DV.DAS_ID = P.DASId
    LEFT JOIN DAS_DD_ProjProduct AS PP ON PP.ProjectId = P.ProjectId
    LEFT JOIN DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
    LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
    LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID
	 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
	INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
    WHERE P.DASId IN (SELECT Code FROM DAS_DD_TransactionLogTAB WHERE EmpRole = @LastRole AND Status = 3 AND FormId = 2)
	AND  (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
    GROUP BY P.DASId,P.DASCode,DP.ProjectId, P.IsDASClosed,DP.CreatedBy,LatestPOR.EmpId , DP.RequestCreatedOn, DP.CustomerName, DP.CustomerCity, P.AcademicSpeciality,P.Honorarium, DP.TeamId,
    LatestPOR.UploadedOn,DV.VerificationDoneby,DV.VerificationDoneon, DV.VerficationOutcome, DV.VerfierRemark,DV.NotToBeVerified,P.NoofMonths;
END
GO
