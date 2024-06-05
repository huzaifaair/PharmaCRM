IF OBJECT_ID('dbo.DAS_SP_UpdateAcknowledgementProofOfReceiptPolicyMultiple', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_SP_UpdateAcknowledgementProofOfReceiptPolicyMultiple
END
GO

CREATE PROCEDURE DAS_SP_UpdateAcknowledgementProofOfReceiptPolicyMultiple 
    @AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT,
    @Id INT
AS
BEGIN
UPDATE DAS_DD_InsertProofOfReceipt 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE Id = @Id AND  DAS_ID = @DASId;
END
GO


