-- added by:  Muhammad Shoaib on 08th March 24 ---

CREATE PROCEDURE DD_SP_GetEmployeeData
    @EmployeeId INT
AS
BEGIN
    SELECT *
    FROM [dbo].vEmployeeAll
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

--added by : Muhammad Shoab on 12 March 2024---

CREATE PROCEDURE DD_SP_GetTerritoryNameByTeamId
@teamId varchar(50)
AS
BEGIN
	SELECT * FROM [dbo].[tblTerritoryMasterNew] WHERE TeamId = @teamId
END




--added by : Muhammad Shoab on 14 March 2024---

CREATE PROCEDURE DD_SP_GetTeamAndTerritoriesByEmployeeId
    @EmployeeId NVARCHAR(50)
AS
BEGIN
    SELECT T.*, TM.TerritoryID, TM.TerritoryName, SS_Team.Name
    FROM TblEmpTeamsNew AS T
    JOIN tblTerritoryMasterNew AS TM ON T.TeamId = TM.TeamId
    JOIN SS_Team ON T.TeamId = SS_Team.TeamId
    WHERE T.EmpId = @EmployeeId
END


CREATE PROCEDURE DD_SP_GETSPODETAILS_USING_TERRITORYID
 @TerritoryId NVARCHAR(50)
AS
BEGIN
	SELECT TS.TerritoryID, TS.SPOEmpCode, TSM.SPOId, TSM.SPO AS SPOName
    FROM tblTerritorySPODetailNew TS
    LEFT JOIN tblTerritorySPOmasterNew TSM ON TS.SPOEmpCode = TSM.SPOId
    WHERE TS.TerritoryID = @TerritoryId
END
