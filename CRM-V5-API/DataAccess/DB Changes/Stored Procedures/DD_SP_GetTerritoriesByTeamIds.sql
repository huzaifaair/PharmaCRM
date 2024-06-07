IF OBJECT_ID('dbo.DD_SP_GetTerritoriesByTeamIds', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTerritoriesByTeamIds
END
GO



CREATE PROCEDURE DD_SP_GetTerritoriesByTeamIds
    @TeamIds VARCHAR(MAX)
AS
BEGIN
    DECLARE @TeamIdTable TABLE (TeamId INT);

    INSERT INTO @TeamIdTable (TeamId)
    SELECT CAST(Value AS INT)
    FROM dbo.SplitString(@TeamIds, ',');
	    SELECT TerritoryId, TerritoryName
    FROM tblTerritoryMasterNew
    WHERE TeamId IN (SELECT TeamId FROM @TeamIdTable);
END
GO

