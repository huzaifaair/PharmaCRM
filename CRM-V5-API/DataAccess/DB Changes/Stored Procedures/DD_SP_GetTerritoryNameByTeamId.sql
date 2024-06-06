
IF OBJECT_ID('dbo.DD_SP_GetTerritoryNameByTeamId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTerritoryNameByTeamId
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetTerritoryNameByTeamId
	@teamId NVARCHAR(50)
AS
	BEGIN
		 SELECT * FROM [dbo].[tblTerritoryMasterNew] WHERE TeamId = @teamId
	END
GO