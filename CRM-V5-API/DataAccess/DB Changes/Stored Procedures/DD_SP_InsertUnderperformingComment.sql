IF OBJECT_ID('dbo.DD_SP_InsertUnderperformingComment', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertUnderperformingComment
END
GO

--added by : Muhammad Shoaib On 21 May 2024
Create Procedure DD_SP_InsertUnderperformingComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@UserRole VARCHAR(50),
@ProjectId INT,
@EntryDate DateTime = NULL
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			INSERT INTO DAS_DD_InsertUnderperformingComment(Comment, AddedOn, AddedBy, ProjectId, UserRole) VALUES (@Comment,ISNULL(@EntryDate,GETDATE()) , @AddedBy,@ProjectId, @UserRole)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO
