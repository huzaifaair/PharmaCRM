IF OBJECT_ID('dbo.ApprovedOrReject_DAS_SP_ForMobile', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.ApprovedOrReject_DAS_SP_ForMobile
END
GO

CREATE PROCEDURE ApprovedOrReject_DAS_SP_ForMobile
@ProjectStatusId int,
@DasId int, 
@ProjectId int, 
@EmpId int, 
@EmpRole varchar(50),
@EntryDate DateTime
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			
			if(@ProjectStatusId = 16)
			BEGIN
				UPDATE DAS_DD_Project 
				SET ProjectStatusId = @ProjectStatusId WHERE ProjectId =@ProjectId

				Insert DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@ProjectId , @EmpId , ISNULL(@EntryDate,GETDATE() ), @EmpRole , @ProjectStatusId , 4)
			
			END
			
			UPDATE DAS_DD_DASProject 
			SET ProjectStatusId = @ProjectStatusId 
			WHERE DASId =@DASId


			Insert DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@DasId , @EmpId , ISNULL(@EntryDate,GETDATE() ), @EmpRole , @ProjectStatusId , 6)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO

