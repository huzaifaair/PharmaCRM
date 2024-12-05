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
	Select EmpId, EmpCode,Name as EmployeeName,MainDepartment, Department,Designation,Active from vEmployeeAll 
	Where ActiveId <> 0
	Order By Name ASC
end;
GO

