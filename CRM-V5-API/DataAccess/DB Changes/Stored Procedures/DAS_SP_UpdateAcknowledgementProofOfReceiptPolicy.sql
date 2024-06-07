IF OBJECT_ID('dbo.DAS_SP_UpdateAcknowledgementProofOfReceiptPolicy', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_SP_UpdateAcknowledgementProofOfReceiptPolicy
END
GO


CREATE PROCEDURE DAS_SP_UpdateAcknowledgementProofOfReceiptPolicy 
    @AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT
AS
BEGIN
UPDATE DAS_DD_InsertProofOfReceipt 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE DAS_ID = @DASId;
END
GO