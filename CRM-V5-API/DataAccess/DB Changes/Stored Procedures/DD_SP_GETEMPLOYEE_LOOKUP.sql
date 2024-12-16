IF OBJECT_ID('dbo.DD_SP_GETEMPLOYEE_LOOKUP', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETEMPLOYEE_LOOKUP
END
GO

create procedure DD_SP_GETEMPLOYEE_LOOKUP
AS
begin
	set nocount on;
	Select _emp.EmpId, _emp.EmpCode,Name as EmployeeName,MainDepartment, Department,Designation,Active, roleMap.Role from vEmployeeAll _emp
	INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
	Where ActiveId <> 0
	Order By Name ASC
end;
GO

