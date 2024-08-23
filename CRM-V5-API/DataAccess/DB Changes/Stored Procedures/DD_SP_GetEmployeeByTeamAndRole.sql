CREATE PROCEDURE DD_SP_GetEmployeeByTeamAndRole
        @ProjectId INT,         
    @Role NVARCHAR(50)     
AS
BEGIN
    -- Optional: Add error handling or any initial setup
    SET NOCOUNT ON;
	DECLARE @TeamId INT;

	Select @TeamId = TeamId From DAS_DD_Project Where ProjectId = @ProjectId;
    SELECT TOP 1 _emp.EmpId
    FROM TblEmployee AS _emp
    INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
    INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
    WHERE T.TeamId = @TeamId 
      AND roleMap.Role = @Role;
END;