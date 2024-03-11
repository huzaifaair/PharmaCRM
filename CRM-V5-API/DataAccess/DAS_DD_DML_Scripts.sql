-- added by:  Muhammad Shoaib on 08th March 24 ---

CREATE PROCEDURE DD_SP_GetEmployeeData
    @EmployeeId INT
AS
BEGIN
    SELECT *
    FROM [dbo].[tblEmployee]
    WHERE EmpId = @EmployeeId;
END

CREATE PROCEDURE DD_SP_GetRoleDesignationData
    @DesignationId INT
AS
BEGIN
    SELECT *
    FROM [dbo].[SS_RoleDesignationMapping]
    WHERE DsgIds = @DesignationId;
END


CREATE PROCEDURE DD_SP_GetUserData
    @UserId NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SELECT * FROM [dbo].[Users] WHERE UserId = @UserId and Password = @Password;
END


CREATE PROCEDURE DD_SP_GetUserMappingData
    @UserId NVARCHAR(50)
AS
BEGIN
    SELECT * FROM [dbo].[UserMapping] WHERE UserId = @UserId;
END


