IF OBJECT_ID('dbo.DD_SP_GetDoctorsConsentRefusal', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDoctorsConsentRefusal
END
GO


--added by Safra on 14-May-24
CREATE PROCEDURE DD_SP_GetDoctorsConsentRefusal
AS
    BEGIN
		Select P.DASId, (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, ApprovedOn = getDate(), P.Honorarium, P.CustomerName, P.CustomerSpeciality, B.Brick ,
		P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
		C.Refusal ,(select Name from vEmployeeAll Where EmpId = C.AcknowledgedBy) as AcknowledgedBy , C.AcknowledgedOn

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId

LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID

LEFT JOIN DAS_DD_InsertConsentPolicy C ON P.DASId = C.DAS_ID
WHERE C.Refusal IS NOT NULL AND C.Refusal <> '' AND C.AcknowledgedBy IS NULL

    END
GO