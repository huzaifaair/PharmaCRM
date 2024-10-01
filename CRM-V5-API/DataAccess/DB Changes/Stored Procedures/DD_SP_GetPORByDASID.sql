IF OBJECT_ID('dbo.DD_SP_GetPORByDASID', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPORByDASID
END
GO


--added by : Safra On 30 May 2024
CREATE PROCEDURE DD_SP_GetPORByDASID
	@DASID INT
AS
BEGIN
	Select C.Id, P.DASId,P.DASCode,  C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,C.Refusal, C.UploadConsent

FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.DAS_ID = @DASID
END
GO

