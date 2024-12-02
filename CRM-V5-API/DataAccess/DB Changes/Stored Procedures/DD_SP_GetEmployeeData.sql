-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GetEmployeeData', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetEmployeeData
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetEmployeeData
 @EmployeeId INT
AS
	BEGIN
		SELECT vemployeeAll.EmpId, vemployeeAll.Name, vemployeeAll.Email, vemployeeAll.Mobile, vemployeeAll.Designation, vemployeeAll.city,tblEmpTeamsNew.TeamId,SS_Team.Name as TeamName from vemployeeAll 
		left join tblEmpTeamsNew on tblEmpTeamsNew.EmpId = vemployeeAll.EmpId
		left join SS_RoleDesignationMapping on SS_RoleDesignationMapping.EmpId = vemployeeAll.EmpId
		left join SS_Team on SS_Team.TeamId = tblEmpTeamsNew.TeamId
		WHERE vemployeeAll.EmpId = @EmployeeId
	END
GO
