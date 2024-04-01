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




--added by : Muhammad Shoaib on 15 March 2024

CREATE TABLE DAS_DD_ProjMedical (
    DAS_DD_ProjMedicalId INT PRIMARY KEY IDENTITY(1,1),
	ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId), 	
    MedicalStoreId VARCHAR(8) ,
    SalesShare DECIMAL(5, 2) 
);

CREATE TABLE DAS_DD_ProjProduct (
    DAS_DD_ProjProduct INT PRIMARY KEY IDENTITY(1,1),   
	ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId), 	
	ProductId VARCHAR(10) ,
	Units int,
	[Value]  DECIMAL(5, 2)
);

CREATE TABLE DAS_DD_ProjTeams (
     DAS_DD_ProjTeams INT PRIMARY KEY IDENTITY(1,1),   
	 FK_TeamId INT foreign key references  SS_Team(TeamId),   
	 FK_DAS_DD_ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),  		
	 EmployeeId int 
);

CREATE TABLE DAS_DD_Project (
    ProjectId INT PRIMARY KEY IDENTITY(1,1),
    TerritoryId VARCHAR(50),
    SPO_Name VARCHAR(50),
	CustomerName VARCHAR(50),
    CustomerCode VARCHAR(50),
    CustomerSpeciality VARCHAR(50),
    CustomerCity VARCHAR(50),
    LastClosingMonth DATETIME,
    TrackingRequest DATETIME,
    ProjectDuration INT,	    
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id)
);

--added by : Muhammad Shoaib on 18 March 2024 

CREATE TABLE DAS_DD_ProjectStatus(
Id int primary key identity(1,1),
[Status] varchar(20)
)



--added by : Muhammad Shoaib on 19 March 2024 


CREATE PROCEDURE DD_SP_GETPROJECTBYSTATUS
	@Status int 
AS
BEGIN
	select * from DAS_DD_Project where ProjectStatusId = @Status
END


-- added by : S.M.Owais on 21 March 2024

CREATE TABLE DAS_DD_DASProject (
    DASId INT PRIMARY KEY IDENTITY(1,1),
    TerritoryId VARCHAR(50),
    SPO_Name VARCHAR(50),
	CustomerName VARCHAR(50),
    CustomerCode VARCHAR(50),
    CustomerSpeciality VARCHAR(50),
    CustomerCity VARCHAR(50),
    AcademicSpeciality VARCHAR(50),
    PlannedExecutionDate DATETIME,
    CreatedOn DATETIME,
    Honorarium DECIMAL(18, 2),
    NoofMonths INT,	    
    MonthlyInstallments DECIMAL(18, 2),
    PaymentMode INT,	    
    Beneficiary VARCHAR(50),	    
    Bankname VARCHAR(50),	    
    IBAN VARCHAR(100),	    
    TitleofAccount VARCHAR(100),	    
    ProjectId INT FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id)
);

CREATE TABLE DAS_DD_DASVendorQuotation(
    Id int primary key identity(1,1),
    [Vendorname] varchar(20),
    [Amount] decimal(18,2),
    [FilePath] NVARCHAR(max),
    [IsRecommended] bit,
    DASId INT FOREIGN KEY REFERENCES DAS_DD_DASProject(DASId),
);


CREATE TABLE DAS_DD_AcademicService(
    Id int primary key,
    [Description] varchar(20),
    [ApprovedBy] int,
    [ApprovedOn] DATETIME
);

CREATE PROCEDURE DD_SP_GETDAS
    @DASId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.*, t.TeamId, team.Name
    FROM [DAS_DD_DASProject] AS d
    INNER JOIN [tblTerritoryMasterNew] AS t ON d.TerritoryId = t.TerritoryId
	INNER JOIN [SS_Team] as team ON t.TeamId = team.TeamId
    WHERE d.DASId = @DASId;
END;


CREATE PROCEDURE DD_SP_UPDATEDASSTATUS
    @DASId INT,
    @ProjectStatusId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RowCount INT;

    UPDATE [DAS_DD_DASProject]
    SET ProjectStatusId = @ProjectStatusId
    WHERE DASId = @DASId;

    SET @RowCount = @@ROWCOUNT;

    IF @RowCount > 0
    BEGIN
        EXEC DD_SP_GETDAS @DASId
    END
    ELSE
    BEGIN
       SELECT TOP 0 * FROM [DAS_DD_DASProject]
    END
END;

