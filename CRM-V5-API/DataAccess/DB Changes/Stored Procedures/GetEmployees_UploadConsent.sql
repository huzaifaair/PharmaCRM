IF OBJECT_ID('dbo.GetEmployees_UploadConsent', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.GetEmployees_UploadConsent
END
GO 

CREATE PROCEDURE GetEmployees_UploadConsent
    @TeamId INT,
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT _emp.EmpId, _emp.FirstName, _emp.EmpCode  
    FROM TblEmployee AS _emp
    INNER JOIN SS_RoleDesignationMapping AS roleMap ON _emp.EmpId = roleMap.EmpId OR _emp.DsgId = roleMap.DsgIds
    INNER JOIN tblEmpTeamsNew AS T ON T.EmpId = _emp.EmpId
    WHERE T.TeamId = @TeamId AND _emp.Active <> 0 AND roleMap.Role IN (@Role);
END;
