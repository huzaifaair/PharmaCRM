IF OBJECT_ID('dbo.DD_SP_UserLogin_AuditTrailUpdate', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UserLogin_AuditTrailUpdate
END
GO
CREATE PROCEDURE DD_SP_UserLogin_AuditTrailUpdate
    @AuditDate DATETIME,
    @AuditUser NVARCHAR(50),
    @AppId NVARCHAR(50),
    @LoggedIn CHAR(1),
    @LoggedFrom NVARCHAR(50),
    @Terminal NVARCHAR(50),
    @AuditFlag CHAR(1),
    @AuditId INT OUTPUT -- Output parameter to return the generated AuditId
AS
BEGIN
    SET NOCOUNT ON;

    -- Insert the login activity into AuditTrail
    INSERT INTO [Security].[dbo].[AuditTrail] 
    (AuditDate, AuditUser, AppId, LoggedIn, LoggedFrom, Terminal, AuditFlag) 
    VALUES
    (HCMS.dbo.fn_general_getlocaldatetimeCompanyWise(1), @AuditUser, @AppId, @LoggedIn, @LoggedFrom, @Terminal, @AuditFlag);

    -- Return the generated AuditId
    SET @AuditId = SCOPE_IDENTITY();
END;
