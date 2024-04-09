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
    TerritoryId nvarchar(50),
    SPO_Name VARCHAR(50),
	CustomerName VARCHAR(50),
    CustomerCode VARCHAR(50),
    CustomerSpeciality VARCHAR(50),
    CustomerCity VARCHAR(50),
    LastClosingMonth DATETIME,
    TrackingRequest DATETIME,
    ProjectDuration INT,	    
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id),
    RequestCreatedOn DATE,
    CreatedBy VARCHAR(100)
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



-- added by : Muhammad Shoaib on 22 March 2024
CREATE PROCEDURE DD_SP_InsertProject
    @TerritoryId NVARCHAR(50),
    @SPO_Name NVARCHAR(100),
    @CustomerName NVARCHAR(100),
    @CustomerCode NVARCHAR(50),
    @CustomerSpeciality NVARCHAR(50),
    @CustomerCity NVARCHAR(50),
    @LastClosingMonth DATE,
    @TrackingRequest DATE,
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @RequestCreatedOn DATE,
    @CreatedBy NVARCHAR(50),
	@TeamId VARCHAR(100),
	@TeamName VARCHAR(100) 
AS
BEGIN
    INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, LastClosingMonth, TrackingRequest, ProjectDuration, ProjectStatusId, RequestCreatedOn, CreatedBy, TeamId, TeamName) 
    VALUES (@TerritoryId, @SPO_Name, @CustomerName, @CustomerCode, @CustomerSpeciality, @CustomerCity, @LastClosingMonth, @TrackingRequest, @ProjectDuration, @ProjectStatusId, @RequestCreatedOn, @CreatedBy, @TeamId, @TeamName);

    SELECT SCOPE_IDENTITY() AS ProjectId;
END;
GO


CREATE PROCEDURE DD_SP_InsertProjProduct
    @ProjectId INT,
    @ProductId INT,
    @Units INT,
    @Value DECIMAL(18, 2),
    @InsertedProductId INT OUTPUT
AS
BEGIN
     SET NOCOUNT ON;

    INSERT INTO DAS_DD_ProjProduct (ProjectId, ProductId, Units, Value)
    VALUES (@ProjectId, @ProductId, @Units, @Value);

    SET @InsertedProductId = SCOPE_IDENTITY();
END;


CREATE PROCEDURE DD_SP_InsertProjTeam
    @FK_TeamId INT,
    @FK_DAS_DD_ProjectId INT,
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_ProjTeams (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
    VALUES (@FK_TeamId, @FK_DAS_DD_ProjectId, @EmployeeId);
END;


CREATE TABLE DAS_DD_CompetitorProduct(
     Id INT PRIMARY KEY IDENTITY(1,1),   
	 ProductId INT foreign key references DAS_DD_ProjProduct(DAS_DD_ProjProduct),   
	 ProductName varchar(50),  		
	 Units int 
);

CREATE PROCEDURE DD_SP_GETTeams
AS
BEGIN   
    SELECT * FROM SS_Team;
END;



CREATE PROCEDURE DD_SP_InsertCompetitorProduct
    @ProductId INT,
    @ProductName NVARCHAR(100),
    @Units INT
AS
BEGIN
    INSERT INTO DAS_DD_CompetitorProduct (ProductId, ProductName, Units)
    VALUES (@ProductId, @ProductName, @Units);
END;


CREATE PROCEDURE DD_SP_GetPendingProjectsAtMyEnd
    @ProjectStatusId INT,
    @TeamId INT
AS
BEGIN
     SELECT P.ProjectId, P.TerritoryId, P.SPO_Name,
           p.CustomerName, p.CustomerCode, p.CustomerSpeciality, p.CustomerCity,
           P.LastClosingMonth, P.TrackingRequest, P.ProjectDuration,
           P.ProjectStatusId, P.RequestCreatedOn, P.CreatedBy,
           PT.FK_TeamId,
           ISNULL(T.Name, '') AS TeamName
    FROM DAS_DD_Project AS P
    JOIN DAS_DD_ProjTeams AS PT ON P.ProjectId = PT.FK_DAS_DD_ProjectId
    LEFT JOIN SS_Team AS T ON PT.FK_TeamId = T.TeamId
    WHERE P.ProjectStatusId = @ProjectStatusId
      AND PT.FK_TeamId = @TeamId;
END;




-- added by : Muhammad Shoaib on 25 March 2024

CREATE PROCEDURE DD_SP_UpdateProject
    @SPO_Name NVARCHAR(100),
    @TerritoryId INT,
    @CustomerName NVARCHAR(100),
    @CustomerCode NVARCHAR(50),
    @CustomerSpeciality NVARCHAR(50),
    @CustomerCity NVARCHAR(50),
    @LastClosingMonth DATE,
    @TrackingRequest DATE,
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @RequestCreatedOn DATE,
    @CreatedBy NVARCHAR(50),
    @ProjectId INT
AS
BEGIN
    UPDATE DAS_DD_Project
    SET SPO_Name = @SPO_Name,
        TerritoryId = @TerritoryId,
        CustomerName = @CustomerName,
        CustomerCode = @CustomerCode,
        CustomerSpeciality = @CustomerSpeciality,
        CustomerCity = @CustomerCity,
        LastClosingMonth = @LastClosingMonth,
        TrackingRequest = @TrackingRequest,
        ProjectDuration = @ProjectDuration,
        ProjectStatusId = @ProjectStatusId,
        RequestCreatedOn = @RequestCreatedOn,
         CreatedBy = @CreatedBy
    WHERE ProjectId = @ProjectId;
END;




-- added by : Muhammad Shoaib on 26 March 2024
CREATE PROCEDURE DD_SP_UpdateProjMedical
    @SalesShare DECIMAL(18, 2),
    @MedicalStoreId INT,
    @ProjectId INT
AS
BEGIN
    UPDATE DAS_DD_ProjMedical
    SET SalesShare = @SalesShare,
        MedicalStoreId = @MedicalStoreId
    WHERE ProjectId = @ProjectId;
END;

CREATE PROCEDURE DD_SP_UpdateProjProduct
    @ProductId INT,
    @Units INT,
    @Value DECIMAL(18, 2),
    @ProjectId INT
AS
BEGIN
    UPDATE DAS_DD_ProjProduct
    SET ProductId = @ProductId,
        Units = @Units,
        Value = @Value
    WHERE ProjectId = @ProjectId;
END;

CREATE PROCEDURE DD_SP_UpdateCompetitorProduct
    @ProductName NVARCHAR(100),
    @Units INT,
    @ProductId INT
AS
BEGIN
    UPDATE DAS_DD_CompetitorProduct
    SET ProductName = @ProductName,
        Units = @Units
    WHERE ProductId = @ProductId;
END;


CREATE PROCEDURE DD_SP_UpdateProjTeams
    @FK_TeamId INT,
    @EmployeeId INT,
    @FK_DAS_DD_ProjectId INT
AS
BEGIN
    UPDATE DAS_DD_ProjTeams
    SET FK_TeamId = @FK_TeamId,
        EmployeeId = @EmployeeId
    WHERE FK_DAS_DD_ProjectId = @FK_DAS_DD_ProjectId;
END;


-- added by : Muhammad Shoaib on 03 April 2024
CREATE PROCEDURE DD_SP_InsertDASVendorQuotation
    @Vendorname NVARCHAR(MAX),
    @Amount DECIMAL(18, 2),
    @FilePath NVARCHAR(MAX),
    @DASId INT,
    @IsRecommended BIT
AS
BEGIN
    INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, FilePath, DASId, IsRecommended)
    VALUES (@Vendorname, @Amount, @FilePath, @DASId, @IsRecommended)
END




CREATE PROCEDURE DD_SP_InsertDASProjectForWeb
    @AcademicSpeciality NVARCHAR(100),
    @PlannedExecutionDate DATE,
    @Honorarium DECIMAL(18, 2),
    @NoofMonths INT,
    @MonthlyInstallments DECIMAL(18, 2),
    @PaymentMode NVARCHAR(50),
    @Beneficiary NVARCHAR(100),
    @Bankname NVARCHAR(100),
    @IBAN NVARCHAR(50),
    @TitleofAccount NVARCHAR(100),
    @ProjectId INT,
    @ProjectStatusId INT,
    @DASId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [PharmaCRM].[dbo].[DAS_DD_DASProject] (
        AcademicSpeciality, PlannedExecutionDate, Honorarium, NoofMonths, MonthlyInstallments,
        PaymentMode, Beneficiary, Bankname, IBAN, TitleofAccount, ProjectId,
        ProjectStatusId
    )
    VALUES (
        @AcademicSpeciality, @PlannedExecutionDate, @Honorarium, @NoofMonths, @MonthlyInstallments,
        @PaymentMode, @Beneficiary, @Bankname, @IBAN, @TitleofAccount, @ProjectId,
        @ProjectStatusId
    );
    SET @DASId = SCOPE_IDENTITY();
END
