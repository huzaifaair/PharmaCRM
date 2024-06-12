IF OBJECT_ID('dbo.DD_SP_DashboardAPIs', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DashboardAPIs
END
GO

CREATE PROCEDURE DD_SP_DashboardAPIs
    @Type INT,
    @Status INT
AS
BEGIN
    BEGIN TRY
        IF (@Type = 1)
        BEGIN
            SELECT COUNT(*) AS PendingDAS
            FROM DAS_DD_DASProject
            WHERE ProjectStatusId = @Status;
        END
        ELSE IF (@Type = 2)
        BEGIN
            SELECT COUNT(*) AS PendingProject
            FROM DAS_DD_Project
            WHERE ProjectStatusId = @Status;
        END
        ELSE
        BEGIN
            RAISERROR('Invalid Type parameter value. Accepted values are 1 and 2.', 16, 1);
        END
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT 
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO