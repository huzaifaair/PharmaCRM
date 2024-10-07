IF OBJECT_ID('dbo.DD_SP_GetPORByDASIDMultiple', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPORByDASIDMultiple
END
GO


CREATE PROCEDURE DD_SP_GetPORByDASIDMultiple
	@DASID INT
AS
BEGIN
	Select C.Id, P.DASId,P.DASCode,  C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,C.Refusal, C.UploadConsent

FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.DAS_ID = @DASID AND (C.IsAckowledge != 1  OR C.IsAckowledge IS NULL)
END
GO

