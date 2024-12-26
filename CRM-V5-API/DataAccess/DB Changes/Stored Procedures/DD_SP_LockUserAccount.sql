IF OBJECT_ID('dbo.DD_SP_LockUserAccount', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_LockUserAccount
END
GO

CREATE PROCEDURE DD_SP_LockUserAccount	
	@UserID VARCHAR(100),
    @Delflag CHAR(1),
    @DisabledFrom VARCHAR(50),
    @ENTUser VARCHAR(100),
    @ENTDateTime DATETIME,
    @ENTTerminal VARCHAR(50),
    @EntTerminalIP VARCHAR(50)
AS
BEGIN
	 SET NOCOUNT ON;

    BEGIN TRY
        -- Update user status and locked account information
        UPDATE [Security].[dbo].[Users]
        SET 
            Delflag = @Delflag,
            DisabledFrom = @DisabledFrom,
            ENTUser = @ENTUser,
            ENTDateTime = HCMS.dbo.fn_general_getlocaldatetimeCompanyWise(1), --@ENTDateTime,
            ENTTerminal = @ENTTerminal,
            EntTerminalIP = @EntTerminalIP
        WHERE 
            UserID = @UserID;
    END TRY
    BEGIN CATCH
        -- Handle errors
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO