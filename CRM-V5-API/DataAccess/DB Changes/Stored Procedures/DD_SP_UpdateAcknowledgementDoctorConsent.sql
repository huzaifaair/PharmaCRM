IF OBJECT_ID('dbo.DD_SP_UpdateAcknowledgementDoctorConsent', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateAcknowledgementDoctorConsent
END
GO

CREATE PROCEDURE DD_SP_UpdateAcknowledgementDoctorConsent
	@AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT
AS
BEGIN
  UPDATE DAS_DD_InsertConsentPolicy 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE DAS_ID = @DASId;
END
GO