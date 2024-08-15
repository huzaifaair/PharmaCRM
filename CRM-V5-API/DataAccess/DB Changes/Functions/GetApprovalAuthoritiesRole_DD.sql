CREATE FUNCTION [dbo].[GetApprovalAuthoritiesRole_DD] (@policyId INT)
RETURNS @RoleTable TABLE (
    Role NVARCHAR(50)
)
AS
BEGIN
    DECLARE @json NVARCHAR(MAX) = (SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @policyId);

    SET @json = REPLACE(REPLACE(REPLACE(@json, CHAR(13), ''), CHAR(10), ''), ' ', '');
    DECLARE @startIndex INT = CHARINDEX('"Role":[{', @json) + LEN('"Role":[');
    DECLARE @endIndex INT = CHARINDEX(']', @json, @startIndex);
    DECLARE @roleArray NVARCHAR(MAX) = SUBSTRING(@json, @startIndex, @endIndex - @startIndex + 1);

    WHILE CHARINDEX('{', @roleArray) > 0
    BEGIN
        DECLARE @objectEndIndex INT = CHARINDEX('}', @roleArray);
        DECLARE @object NVARCHAR(MAX) = SUBSTRING(@roleArray, 1, @objectEndIndex);
        DECLARE @role NVARCHAR(50) = LTRIM(RTRIM(SUBSTRING(@object, CHARINDEX('"Role":"', @object) + LEN('"Role":"'), CHARINDEX('","RoleVal"', @object) - CHARINDEX('"Role":"', @object) - LEN('"Role":"'))));
        DECLARE @roleVal BIT = CASE WHEN CHARINDEX('"RoleVal":true', @object) > 0 THEN 1 ELSE 0 END;

        IF @roleVal = 1
        BEGIN
            INSERT INTO @RoleTable (Role) VALUES (@role);
        END

        SET @roleArray = SUBSTRING(@roleArray, @objectEndIndex + 1, LEN(@roleArray) - @objectEndIndex);
    END

    RETURN;
END;
