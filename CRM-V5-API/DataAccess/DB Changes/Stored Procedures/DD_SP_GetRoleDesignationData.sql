-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GetRoleDesignationData', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRoleDesignationData
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetRoleDesignationData
@DesignationId INT
AS
	BEGIN
    	SELECT *
        FROM [dbo].[SS_RoleDesignationMapping]
        WHERE DsgIds = @DesignationId;
	END
GO
