IF OBJECT_ID('dbo.DD_SP_InsertConsentUpload', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertConsentUpload
END
GO

Create Procedure DD_SP_InsertConsentUpload
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Upload NVARCHAR(MAX),
@EntryDate DateTime
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			IF Not Exists (Select * from DAS_DD_InsertConsentPolicy Where Das_Id = @DasId)
			BEGIN
				INSERT INTO DAS_DD_InsertConsentPolicy(UploadConsent, DAS_ID, UploadedOn,IsRefused) VALUES(@Upload, @DasId, ISNULL(@EntryDate,GETDATE()) ,0)

				 SET @constId = SCOPE_IDENTITY();

				INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , ISNULL(@EntryDate,GETDATE())  , @EmpRole, @StatusId , 3)
				COMMIT TRANSACTION

				Select 0 as ResultValue, 'Save SuccessFully' as Message
			END
			ELSE
			BEGIN
				Select 1 as ResultValue , 'Consent Already Exists' as Message
			END
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO

