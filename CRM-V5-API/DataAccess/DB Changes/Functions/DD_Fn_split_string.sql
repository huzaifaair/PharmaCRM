CREATE FUNCTION DD_Fn_split_string
(
    @in_string VARCHAR(MAX),
    @delimiter CHAR(1)
)
RETURNS @list TABLE(tuple VARCHAR(100))
AS
BEGIN
    WHILE LEN(@in_string) > 0
    BEGIN
        INSERT INTO @list(tuple)
        SELECT LEFT(@in_string, CHARINDEX(@delimiter, @in_string + @delimiter) - 1) AS tuple

        SET @in_string = STUFF(@in_string, 1, CHARINDEX(@delimiter, @in_string + @delimiter), '')
    END
    RETURN
END
