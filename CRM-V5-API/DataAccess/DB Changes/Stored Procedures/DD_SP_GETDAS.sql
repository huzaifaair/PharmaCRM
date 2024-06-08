--added by : Muhammad Shoaib on 19 March 2024 
-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GETDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETDAS
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GETDAS
  @DASId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.*, t.TeamId, team.Name
    FROM [DAS_DD_DASProject] AS d
    INNER JOIN [tblTerritoryMasterNew] AS t ON d.TerritoryId = t.TerritoryId
	INNER JOIN [SS_Team] as team ON t.TeamId = team.TeamId
    WHERE d.DASId = @DASId;
END
GO

