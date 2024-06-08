--added by Muhammad Shoaib On 13-May-2024

IF OBJECT_ID('dbo.DD_SP_DelegateTask_For_Consent', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DelegateTask_For_Consent
END
GO



CREATE PROCEDURE DD_SP_DelegateTask_For_Consent
    @UploadConsent NVARCHAR(MAX) = NULL,
    @Refusal NVARCHAR(MAX) = NULL,
	@EmpId INT ,
    @PersonName NVARCHAR(MAX),
    @Designation NVARCHAR(MAX) ,
	@DasId INT
AS
BEGIN
    INSERT INTO DAS_DD_InsertConsentPolicy (UploadConsent, Refusal, EmpId, PersonName, Designation,DAS_ID)
    VALUES (@UploadConsent, @Refusal, @EmpId , @PersonName, @Designation,@DasId);
END

GO