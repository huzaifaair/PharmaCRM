IF OBJECT_ID('dbo.DD_SP_GetUserData', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUserData
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetUserData
 @UserId NVARCHAR(50),
 @Password NVARCHAR(50)
AS
BEGIN
	SELECT * FROM [dbo].[Users] WHERE UserId = @UserId and Password = @Password;
END
GO

