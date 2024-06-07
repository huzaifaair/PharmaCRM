IF OBJECT_ID('dbo.DD_SP_DeleteFcmToken', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DeleteFcmToken
END
GO
--added by : Muhammad Shoaib On 04 June 2024
CREATE PROCEDURE DD_SP_DeleteFcmToken
@UDID VARCHAR(MAX)
AS
BEGIN
   BEGIN TRANSACTION;
	BEGIN TRY
        IF EXISTS (SELECT * FROM DAS_DD_SaveFCMToken WHERE UDID = @UDID)
        BEGIN
            DELETE FROM DAS_DD_SaveFCMToken WHERE UDID = @UDID;
            COMMIT TRANSACTION;
        END
	COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        --PRINT 'Error occurred: ' + ERROR_MESSAGE();
        ROLLBACK TRANSACTION;
    END CATCH;
END;
GO