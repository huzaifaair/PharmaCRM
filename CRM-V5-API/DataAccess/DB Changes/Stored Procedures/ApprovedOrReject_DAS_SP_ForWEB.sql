IF OBJECT_ID('dbo.ApprovedOrReject_DAS_SP_ForWEB', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.ApprovedOrReject_DAS_SP_ForWEB
END
GO

CREATE PROCEDURE ApprovedOrReject_DAS_SP_ForWEB
@ProjectStatus int,
@DasId int, 
@EmpId int, 
@EmpRole varchar(50),
@EntryDate DATETIME
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			Declare @ProjectId int
			Set @ProjectId = (Select ProjectId From DAS_DD_DASProject Where DASId = @DasId)

			Update DAS_DD_DASProject
			Set ProjectStatusId = @ProjectStatus
			Where DASId = @DasId

			--Update DAS_DD_Project
			--Set ProjectStatusId = @ProjectStatus
			--Where ProjectId = @ProjectId

			Insert DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@DasId , @EmpId ,ISNULL( @EntryDate, GETDATE() ), @EmpRole , @ProjectStatus , 1)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO

