IF OBJECT_ID('dbo.DD_SP_GetUserAccountDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUserAccountDetails
END
GO

Create Procedure DD_SP_GetUserAccountDetails
 @UserId NVARCHAR(MAX) = NULL
AS
BEGIN
	select * from [security].[dbo].[users] where [security].[dbo].[FN_GetuseridBYUseridcode]([UserId])= @UserId 
END
Go
