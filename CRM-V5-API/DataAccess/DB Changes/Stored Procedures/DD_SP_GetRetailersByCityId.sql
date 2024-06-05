IF OBJECT_ID('dbo.DD_SP_GetRetailersByCityId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetRetailersByCityId
END
GO


CREATE PROCEDURE DD_SP_GetRetailersByCityId
    @CityId INT
AS
BEGIN
      SELECT 
        a.RetailerID,
        R.Retailer,
        b.CityID,
		R.BrickID,
		BR.Brick

    FROM 
        SS_Retailer_Mapping_Distributor AS a
    INNER JOIN 
        SS_Distributor AS b ON a.DistributorID = b.DistributorID
    INNER JOIN 
        SS_Retailer AS R ON a.RetailerID = R.RetailerID
	 INNER JOIN 
        SS_City AS C ON C.CityID = b.CityID
	 INNER JOIN 
        SS_Brick  AS BR ON BR.BrickID = R.BrickID
    WHERE 
        b.CityID = @CityId;
END;
GO