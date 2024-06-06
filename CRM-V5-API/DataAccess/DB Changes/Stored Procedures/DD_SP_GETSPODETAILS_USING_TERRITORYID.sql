-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GETSPODETAILS_USING_TERRITORYID', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETSPODETAILS_USING_TERRITORYID
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GETSPODETAILS_USING_TERRITORYID
@TerritoryId NVARCHAR(50)
AS
	BEGIN
		SELECT *
        FROM tblTerritoryMasterNew AS t
        INNER JOIN tblTerritorySPODetailNew AS s
        ON t.TerritoryId = s.TerritoryID
        WHERE t.TerritoryId = @TerritoryId ;
	END
GO