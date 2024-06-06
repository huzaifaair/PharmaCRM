IF OBJECT_ID('dbo.DAS_SP_UpdateClosingDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_SP_UpdateClosingDAS
END
GO

CREATE PROCEDURE DAS_SP_UpdateClosingDAS
    @ClosedOn datetime,
    @ClosedBy NVARCHAR(50),   
    @ClosingReason NVARCHAR(MAX),   
	@IsDASClosed bit,
    @DASId INT
AS
BEGIN
UPDATE DAS_DD_DASProject 
    SET ClosedOn = @ClosedOn,
        ClosedBy = @ClosedBy,
		IsDASClosed = @IsDASClosed,
		ClosingReason = @ClosingReason
    WHERE DASId = @DASId;
END
GO



