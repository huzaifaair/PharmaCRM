
IF OBJECT_ID('dbo.DD_SP_InsertReplyComment', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertReplyComment
END
GO


Create Procedure DD_SP_InsertReplyComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@Id INT,
@EntryDate DateTime = NULL
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			INSERT INTO DAS_DD_InsertReplyComment(Comment, AddedOn, AddedBy, CommentID) VALUES (@Comment, ISNULL(@EntryDate,GETDATE())  , @AddedBy, @Id)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO
