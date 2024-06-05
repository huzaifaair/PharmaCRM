IF OBJECT_ID('dbo.DD_SP_GetCityLookup', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetCityLookup
END
GO

CREATE PROCEDURE DD_SP_GetCityLookup
AS
BEGIN
	select CityID, City from SS_City
END
GO
