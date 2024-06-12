IF OBJECT_ID('dbo.DD_SP_DeleteLogoutSession', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DeleteLogoutSession
END
GO


CREATE PROCEDURE DD_SP_DeleteLogoutSession
	@udid VARCHAR(MAX)
AS
BEGIN
	DELETE FROM DAS_DD_SaveFCMToken WHERE UDID = @udid
END
GO