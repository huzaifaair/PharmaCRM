IF OBJECT_ID('dbo.DD_SP_InsertDelegateTaskConsent', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDelegateTaskConsent
END
GO

Create Procedure DD_SP_InsertDelegateTaskConsent
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@PersonName VARCHAR(50),
@EntryDate DateTime

AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @ConstId INT
			INSERT INTO DAS_DD_InsertConsentPolicy(EmpId, PersonName, Designation, DAS_ID) VALUES (@EmpId, @PersonName, @EmpRole, @DasId)
			
			SET @ConstId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@ConstId , @EmpId , ISNULL(@EntryDate,GETDATE()) , @EmpRole, @StatusId , 3)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO