IF OBJECT_ID('dbo.DD_SP_UserLogout_AuditTrailUpdate', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UserLogout_AuditTrailUpdate
END
GO
CREATE PROCEDURE DD_SP_UserLogout_AuditTrailUpdate
    @LogoutDate DATETIME,
    @AuditId INT,
    @AppId NVARCHAR(50),
    @AuditUser NVARCHAR(50),
    @AuditFlag CHAR(1)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [Security].[dbo].[AuditTrail]
    SET LogoutDate = HCMS.dbo.fn_general_getlocaldatetimeCompanyWise(1), --@LogoutDate, 
        LoggedIn = 'N'
    WHERE AuditId = @AuditId 
      AND AppId = @AppId 
      AND AuditUser = @AuditUser 
      AND AuditFlag = @AuditFlag
      AND LogoutDate IS NULL;
END;
