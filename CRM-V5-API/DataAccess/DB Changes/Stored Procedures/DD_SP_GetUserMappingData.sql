-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GetUserMappingData', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUserMappingData
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetUserMappingData
@UserId NVARCHAR(50)
AS
	BEGIN
		SELECT * FROM [dbo].[UserMapping] WHERE UserId = @UserId;
	END
GO