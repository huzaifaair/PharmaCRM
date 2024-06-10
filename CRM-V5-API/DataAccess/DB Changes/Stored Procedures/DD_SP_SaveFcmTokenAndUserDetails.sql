IF OBJECT_ID('dbo.DD_SP_SaveFcmTokenAndUserDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_SaveFcmTokenAndUserDetails
END
GO


Create Procedure DD_SP_SaveFcmTokenAndUserDetails
@userId NVARCHAR(50),
@FcmToken NVARCHAR(MAX), 
@Udid NVARCHAR(MAX), 
@EmpId INT,
@Token NVARCHAR(MAX),
@DeviceType INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			

			INSERT INTO DAS_DD_SaveFCMToken(UserId, FCM_Token, UDID, EmpId, Token, LoginTime, DeviceType) 
			VALUES(@userId, @FcmToken, @Udid, @EmpId, @Token, GETDATE(), @DeviceType)

			COMMIT TRANSACTION;
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO
