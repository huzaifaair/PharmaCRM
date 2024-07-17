
CREATE FUNCTION dbo.fnDistanceBetweenPoints
(
    @lat1 DECIMAL(18, 15),
    @lon1 DECIMAL(18, 15),
    @lat2 DECIMAL(18, 15),
    @lon2 DECIMAL(18, 15)
)
RETURNS DECIMAL(18, 15)
AS
BEGIN
    DECLARE @distance DECIMAL(18, 15);

    -- Calculate distance using the Haversine formula
    SET @distance = 6371.0 * ACOS(
            SIN(RADIANS(@lat1)) * SIN(RADIANS(@lat2)) +
            COS(RADIANS(@lat1)) * COS(RADIANS(@lat2)) *
            COS(RADIANS(@lon2 - @lon1))
        );

    RETURN @distance;
END;
GO