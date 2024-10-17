IF OBJECT_ID('dbo.DD_SP_CreateDASForWeb_EntryLogs', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_CreateDASForWeb_EntryLogs
END
GO

--Added by : Muhammad Shoaib on 24 May 2024

CREATE Procedure DD_SP_CreateDASForWeb_EntryLogs	
@DasId INT,
@EmpId INT, 
@StatusId INT,
@EmpRole VARCHAR(50),
@EntryDate DateTime
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@DasId , @EmpId ,ISNULL(@EntryDate,GETDATE()) , @EmpRole, @StatusId , 2)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO

