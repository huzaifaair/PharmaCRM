IF OBJECT_ID('dbo.DD_SP_GetEmployeeData_Against_Role', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetEmployeeData_Against_Role
END
GO

--added by : Muhammad Shoaib on 30 April 2024
CREATE PROCEDURE DD_SP_GetEmployeeData_Against_Role
	@ntype nvarchar(max) = null
AS
	BEGIN
		if(@ntype = 'SPO')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('District Sales Manager', 'Sales Manager', 'Business Unit Head', 'Product Manager', 'Team Head', 'Team Director');
		else if(@ntype = 'DSM')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Sales Manager', 'Business Unit Head', 'Product Manager', 'Team Head', 'Team Director');
		else if(@ntype = 'SM')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Product Manager', 'Business Unit Head', 'Team Head', 'Team Director');
		else if(@ntype = 'PM')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Business Unit Head', 'Team Head', 'Team Director');
		else if(@ntype = 'BUH')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Team Head', 'Team Director');		
		else if(@ntype = 'Team Head')
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Team Director');
		else
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
	END
GO



