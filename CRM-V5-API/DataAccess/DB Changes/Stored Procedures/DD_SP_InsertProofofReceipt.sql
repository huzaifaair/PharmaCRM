IF OBJECT_ID('dbo.DD_SP_InsertProofofReceipt', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertProofofReceipt
END
GO
--added by : Muhammad Shoaib On 15 May 2024

CREATE Procedure DD_SP_InsertProofofReceipt
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Upload NVARCHAR(MAX),
@ntype INT,
@EntryDate DateTime
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt(UploadConsent, DAS_ID, UploadedOn , IsRefused) VALUES(@Upload, @DasId,ISNULL(@EntryDate,GETDATE())  , 0)

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , ISNULL(@EntryDate,GETDATE()) , @EmpRole, @StatusId , 5)
			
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
