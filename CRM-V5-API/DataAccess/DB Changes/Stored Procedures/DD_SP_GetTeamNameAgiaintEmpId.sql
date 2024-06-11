IF OBJECT_ID('dbo.DD_SP_GetTeamNameAgiaintEmpId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamNameAgiaintEmpId
END
GO

CREATE PROCEDURE DD_SP_GetTeamNameAgiaintEmpId
	@empId INT
AS
BEGIN
	select emp.Name , team.Name as TeamName from vEmployeeAll emp
	JOIN TblEmpTeamsNew t ON emp.EmpId = t.EmpId 
	JOIN SS_Team team ON t.TeamId = team.TeamId
	where emp.EmpId = @empId
END
