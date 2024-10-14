IF OBJECT_ID('dbo.DD_SP_InsertRefusalPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertRefusalPOR
END
GO

--added by : Muhammad Shoaib On 16 May 2024


CREATE Procedure DD_SP_InsertRefusalPOR
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@refusal NVARCHAR(MAX),
@ntype INT,
@EntryDate DateTime = NULL
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @porId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt(Refusal, DAS_ID, UploadedOn, IsRefused) VALUES(@refusal, @DasId,ISNULL(@EntryDate,GETDATE()) ,1)

			 SET @porId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@porId , @EmpId ,ISNULL(@EntryDate,GETDATE())  , @EmpRole, @StatusId , 5)
			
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
