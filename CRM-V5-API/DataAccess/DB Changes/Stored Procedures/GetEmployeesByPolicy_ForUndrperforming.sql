IF OBJECT_ID('dbo.GetEmployeesByPolicy_ForUndrperforming', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.GetEmployeesByPolicy_ForUndrperforming
END
GO
CREATE PROCEDURE [dbo].[GetEmployeesByPolicy_ForUndrperforming]
    @TeamId INT
AS
BEGIN
    DECLARE @json NVARCHAR(MAX);
    DECLARE @ConsentFormAndPORRole NVARCHAR(MAX) = NULL;

    SELECT @json = Settings  FROM DAS_DD_PoliciesDetailTAB  WHERE PolicyId = 1; -- Email Intimation Policy

    SELECT @ConsentFormAndPORRole = JSON_VALUE(@json, '$.ConsentFormAndPOR.ConsentPORUploadIntimation');

    -- Replace 'Product Manager' with 'PM' if it exists in the string
    IF CHARINDEX('Product Manager', @ConsentFormAndPORRole) > 0
    BEGIN
        SET @ConsentFormAndPORRole = REPLACE(@ConsentFormAndPORRole, 'Product Manager', 'PM');
    END

    -- Create a temporary table to hold the split roles
    DECLARE @RoleTable TABLE (Role NVARCHAR(MAX));

    -- Split the roles and insert them into the temporary table
    INSERT INTO @RoleTable (Role)
    SELECT TRIM(tuple) FROM DD_Fn_split_string(@ConsentFormAndPORRole, ',');

    -- Retrieve the employees based on the team and roles
    SELECT _emp.EmpId, _emp.dsgId, _emp.FirstName, _emp.EmpCode FROM TblEmployee AS _emp
    INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
    INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
    WHERE T.TeamId = @TeamId 
      AND _emp.Active <> 0 
      AND roleMap.Role IN (SELECT Role FROM @RoleTable);
END
