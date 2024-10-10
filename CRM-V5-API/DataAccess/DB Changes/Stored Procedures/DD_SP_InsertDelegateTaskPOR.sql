IF OBJECT_ID('dbo.DD_SP_InsertDelegateTaskPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDelegateTaskPOR
END
GO

Create Procedure DD_SP_InsertDelegateTaskPOR
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@PersonName VARCHAR(50),
@ntype INT,
@EntryDate DateTime
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @PorId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt (EmpId, PersonName, Designation, DAS_ID) VALUES (@EmpId, @PersonName, @EmpRole, @DasId)
			
			SET @PorId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@PorId , @EmpId ,ISNULL(@EntryDate,GETDATE())  , @EmpRole, @StatusId , 5)

			IF(@ntype = 1)
				EXEC DD_SP_GETPENDINGPOR 
			ELSE
				EXEC DD_SP_GETPENDINGMULTIPOR


			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO