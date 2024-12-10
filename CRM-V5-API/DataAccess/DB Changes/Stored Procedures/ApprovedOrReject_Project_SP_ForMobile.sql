IF OBJECT_ID('dbo.ApprovedOrReject_Project_SP_ForMobile', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.ApprovedOrReject_Project_SP_ForMobile
END
GO

CREATE PROCEDURE ApprovedOrReject_Project_SP_ForMobile
@ProjectStatusId int,
@ProjectId int
AS
BEGIN
		BEGIN TRY
			
			 UPDATE DAS_DD_Project
				SET ProjectStatusId = @ProjectStatusId
				WHERE ProjectId = @ProjectId;

        -- Check if a record exists in DAS_DD_DASProject with the same ProjectId
        IF EXISTS (SELECT 1 FROM DAS_DD_DASProject WHERE ProjectId = @ProjectId AND @ProjectStatusId = 16)
        BEGIN
            -- If it exists, update its status to the same ProjectStatusId
            UPDATE DAS_DD_DASProject
            SET ProjectStatusId = @ProjectStatusId
            WHERE ProjectId = @ProjectId;
        END
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
	END CATCH
END
GO

