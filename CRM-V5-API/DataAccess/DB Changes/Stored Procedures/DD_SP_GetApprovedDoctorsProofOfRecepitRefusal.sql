IF OBJECT_ID('dbo.DD_SP_GetApprovedDoctorsProofOfRecepitRefusal', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetApprovedDoctorsProofOfRecepitRefusal
END
GO


CREATE PROCEDURE DD_SP_GetApprovedDoctorsProofOfRecepitRefusal
	@userId INT
AS
BEGIN
Select P.DASId,  (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, ApprovedOn = getDate(), P.Honorarium, P.CustomerName, P.CustomerSpeciality, B.Brick ,
P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
C.Refusal , (select Name from vEmployeeAll Where EmpId = C.AcknowledgedBy) as AcknowledgedBy , C.AcknowledgedOn

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.AcknowledgedBy = @userId;
END
GO