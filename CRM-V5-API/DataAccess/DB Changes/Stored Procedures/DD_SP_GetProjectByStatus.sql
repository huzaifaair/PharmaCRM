-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GETPROJECTBYSTATUS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETPROJECTBYSTATUS
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GETPROJECTBYSTATUS
@Status int 
AS
	BEGIN
		SELECT *
        FROM DAS_DD_Project WHERE ProjectStatusId = @Status
	END
GO