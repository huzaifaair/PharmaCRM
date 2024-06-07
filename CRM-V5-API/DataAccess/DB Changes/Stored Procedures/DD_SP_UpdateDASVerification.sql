IF OBJECT_ID('dbo.DD_SP_UpdateDASVerification', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateDASVerification
END
GO

CREATE PROCEDURE DD_SP_UpdateDASVerification
    @DASId INT,
    @VerificationDoneby NVARCHAR(255),
    @VerificationDoneon DATETIME,
    @VerficationOutcome NVARCHAR(255) = NULL, 
    @VerfierRemark NVARCHAR(MAX) = NULL,     
    @NotToBeVerified BIT
AS
BEGIN
    INSERT INTO DAS_DD_DASVerificationTable (DAS_ID, VerificationDoneby, VerificationDoneon, VerficationOutcome, VerfierRemark, NotToBeVerified)
    VALUES (@DASId, @VerificationDoneby, @VerificationDoneon, @VerficationOutcome, @VerfierRemark, @NotToBeVerified)
END
GO