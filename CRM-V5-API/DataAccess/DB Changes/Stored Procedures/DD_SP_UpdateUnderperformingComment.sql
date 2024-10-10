IF OBJECT_ID('dbo.DD_SP_UpdateUnderperformingComment', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateUnderperformingComment
END
GO


Create Procedure DD_SP_UpdateUnderperformingComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@UserRole VARCHAR(50),
@Id INT,
@EntryDate DateTime = NULL
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			UPDATE DAS_DD_InsertUnderperformingComment
			SET Comment = @Comment , AddedOn = ISNULL(@EntryDate,GETDATE()) ,AddedBy = @AddedBy , UserRole = @UserRole 
			WHERE Id  = @Id

			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO
