IF OBJECT_ID('dbo.DD_SP_GetPasswordPolicies', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPasswordPolicies
END
GO
CREATE PROCEDURE [dbo].[DD_SP_GetPasswordPolicies]
AS
BEGIN
	select PolicyLoginTimer, InvalidLoginTries from [Security].[dbo].[PasswordPolicies]
END
GO


