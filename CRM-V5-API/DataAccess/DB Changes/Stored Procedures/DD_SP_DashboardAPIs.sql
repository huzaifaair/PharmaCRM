IF OBJECT_ID('dbo.DD_SP_DashboardAPIs', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DashboardAPIs
END
GO

CREATE PROCEDURE [dbo].[DD_SP_DashboardAPIs]
    @Status INT
AS
BEGIN
    BEGIN TRY        
        BEGIN
            SELECT 'PendingDAS' AS DashboardType,
                COUNT(*) AS Count
            FROM DAS_DD_DASProject
            WHERE ProjectStatusId = @Status
            
            UNION ALL
            
            SELECT 'PendingProject' AS DashboardType,
                COUNT(*) AS Count
            FROM DAS_DD_Project
            WHERE ProjectStatusId = @Status;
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


