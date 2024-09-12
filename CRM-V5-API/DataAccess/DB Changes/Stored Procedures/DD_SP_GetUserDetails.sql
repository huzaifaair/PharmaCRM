IF OBJECT_ID('dbo.DD_SP_GetUserDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetUserDetails
END
GO


CREATE PROCEDURE DD_SP_GetUserDetails
AS
BEGIN
	SELECT Role,_emp.EmpId,Name FROM vEmployeeAll AS _emp
	INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
END
GO