--Tables QUERY 
--added by : Muhammad Shoaib on 15 March 2024

CREATE TABLE DAS_DD_ProjMedical (
    DAS_DD_ProjMedicalId INT PRIMARY KEY IDENTITY(1,1),
	ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId), 	
    MedicalStoreId VARCHAR(8) ,
    SalesShare DECIMAL(5, 2),
	CityId VARCHAR(8) NULL ,
	Brick VARCHAR(100) NULL
);

CREATE TABLE DAS_DD_ProjProduct (
    DAS_DD_ProjProduct INT PRIMARY KEY IDENTITY(1,1),   
	ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId), 	
	ProductId VARCHAR(10) ,
	Units Decimal(18,2) NULL ,
	Value Decimal(18,2) NULL ,
	SalesLastSixMonthsValue Decimal(18,2) NULL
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
    TrackingRequest VARCHAR(50),
    ProjectDuration INT,	    
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id)
);

GO

--added by : Muhammad Shoaib on 18 March 2024 

CREATE TABLE DAS_DD_ProjectStatus(
Id int primary key identity(1,1),
[Status] varchar(20)
)
GO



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
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id),
    CreatedBy VARCHAR(50),
	PendingCount INT,
    ApprovedCount INT,
	TeamId INT,
	IsDASClosed BIT DEFAULT 0,
    ClosingReason NVARCHAR(MAX) NULL,
    ClosedOn DATETIME NULL,
    ClosedBy INT NULL
	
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
    [ApprovedOn] DATETIME,
    Code VARCHAR(10)
);

GO


-- added by : Muhammad Shoaib on 15 April 2024

CREATE TABLE DAS_DD_InsertConsentPolicy
(
    Id INT PRIMARY KEY IDENTITY(1, 1),
    UploadConsent NVARCHAR(MAX) NULL,
    Refusal NVARCHAR(MAX) NULL,
	EmpId INT,
    Designation NVARCHAR(50) NULL,
    PersonName NVARCHAR(50) NULL,
    DAS_ID INT FOREIGN KEY REFERENCES DAS_DD_DASProject(DASId),
	IsAckowledge bit  NULL,
    IsTitleOfAccount bit NULL,
    AcknowledgedBy VARCHAR(50) NULL,
    AcknowledgedOn DATETIME NULL,
	TitleOfAccount NVARCHAR(50) NULL,
	UploadedOn Datetime NULL,
	IsRefused BIT NULL
);
GO


CREATE PROCEDURE DD_SP_InsertQuotation
    @Vendorname NVARCHAR(100),
    @Amount DECIMAL(18, 2),
    @IsRecommended BIT,
    @FilePath NVARCHAR(MAX),
    @DASId INT
AS
BEGIN
    INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, IsRecommended, FilePath, DASId) 
    VALUES (@Vendorname, @Amount, @IsRecommended, @FilePath, @DASId);
END


-- added by : Muhammad Shoaib on 16 April 2024
CREATE TABLE DAS_DD_TeamBudgetSummary
(
    Id INT PRIMARY KEY IDENTITY(1, 1),
    Budget DECIMAL NULL,
    BudgetApprovedDAS DECIMAL NULL,
    BudgetPendingDAS DECIMAL NULL,    
    AddedOn DATETIME NULL,    
	DataYear INT null,
    TeamID INT FOREIGN KEY REFERENCES SS_Team(TeamId)
);
GO

CREATE TABLE DAS_DD_CompetitorProduct (
    Id INT PRIMARY KEY IDENTITY(1, 1),
    ProductId VARCHAR(50),
    ProductName VARCHAR(255),
    Units DECIMAL(18, 2),
	projectId int foreign key references DAS_DD_Project(ProjectId))
GO




CREATE TABLE DAS_DD_TransactionLogTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	Code nVarchar(255),
    EmpId int NOT NULL,
    DataEntryDateTime DATETIME,
    EmpRole nVarchar(255),
	Status int,
	FormId int foreign key references DAS_DD_FormData(Id)
);
GO


--added by Areeb Shahid 03-May-2024
CREATE TABLE DAS_DD_PoliciesMasterTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	Name nVarchar(500),
);
GO

CREATE TABLE DAS_DD_PoliciesDetailTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	PolicyId int FOREIGN KEY REFERENCES DAS_DD_PoliciesMasterTAB(ID), 
	Settings nVarchar(Max) , 
	DataEntryEditUserId Varchar(255) , 
	DataEntryEditDateTime DateTime
);
GO



--added by Muhammad Shoaib On 08-May-2024
CREATE TABLE DAS_DD_BankData(			
Id int primary key identity(1,1),
BankName varchar(50)
)
GO

CREATE TABLE DAS_DD_FormData
(
Id int primary key identity(1,1),
FormName varchar(50)
)
GO

CREATE TABLE DAS_DD_PaymentMode
(
Id int primary key identity(1,1),
Mode varchar(50)
)
GO

CREATE TABLE [dbo].[DAS_DD_AnnualBudget_Teams](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FiscalYear] [nvarchar](50) NOT NULL,
	[TeamId] [nvarchar](50) NOT NULL,
	[TeamName] [nvarchar](100) NOT NULL,
	[BudgetRps] [int] NOT NULL,
	[CanBudgetExceed] [bit] NOT NULL,
	[LastSavedBy] [nvarchar](100) NOT NULL,
	[LastSavedOn] [datetime2](7) NOT NULL
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[DAS_DD_AnnualBudget_Teams] ADD  CONSTRAINT [DF_DAS_DD_AnnualBudget_Teams_CanBudgetExceed]  DEFAULT ((0)) FOR [CanBudgetExceed]
GO


-- added by:  Muhammad Shoaib on 15 May 24 ---
CREAtE TABLE DAS_DD_InsertProofOfReceipt
(
  Id INT PRIMARY KEY IDENTITY(1, 1),
  UploadConsent NVARCHAR(MAX) NULL,
  Refusal NVARCHAR(MAX) NULL,
  EmpId INT,
  Designation NVARCHAR(50) NULL,
  PersonName NVARCHAR(50) NULL,
  DAS_ID INT FOREIGN KEY REFERENCES DAS_DD_DASProject(DASId),
  IsAckowledge bit NULL,
  AcknowledgedBy VARCHAR(50) NULL,
  AcknowledgedOn DATETIME NULL,
  UploadedOn Datetime NULL,
  IsRefused BIT NULL
)

GO


-- added by:  Muhammad Shoaib on 21 May 24 ---
CREATE TABLE DAS_DD_InsertUnderperformingComment
(
	Id INT PRIMARY KEY IDENTITY(1, 1),
	Comment NVARCHAR(MAX) NULL,
	AddedOn DATETIME NULL,
	AddedBy VARCHAR(50) NULL,
	ProjectId INT FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),
	Attachment VARCHAR(MAX) NULL
)
GO


CREATE TABLE DAS_DD_InsertReplyComment
(	
	Id INT PRIMARY KEY IDENTITY(1, 1),
	Comment NVARCHAR(MAX) NULL,
	AddedOn DATETIME NULL,
	AddedBy VARCHAR(50) NULL,
	CommentID INT FOREIGN KEY REFERENCES DAS_DD_InsertUnderperformingComment(Id)
)

GO

--added by : Muhammad Shoaib on 03 June 2024


CREATE TABLE DAS_DD_SaveFCMToken
(
Id INT PRIMARY KEY IDENTITY(1,1),
UserId VARCHAR(50) NULL,
FCM_Token VARCHAR(MAX) NULL,
UDID VARCHAR(MAX) NULL,
EmpId INT NULL,
Token VARCHAR(MAX) NULL,
LoginTime DATETIME NULL,
DeviceType INT NULL,
)
GO


--added  by : Muhammad Shoaib on 06 June 2024

CREATE TABLE DAS_DD_PushNotificationContent
(
	Id INT PRIMARY KEY IDENTITY,
	NotificationLabel INT NULL,
	NotificationSubject VARCHAR(50),
	NotificationContent VARCHAR(MAX)
)

GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
    1,
    'New Project Request',
    '[NOTIFICATION_LABEL]' + CHAR(13) + CHAR(10) +
    '[ROLE_NAME]-[TEAM]-[TERRITORY] has created a new Project Request for Doctor [DOCTOR]. Please review and take action.'
);

GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     2,
    'New Multi-Team Project Request',
    '[NOTIFICATION_LABEL]<bold>' + CHAR(13) + CHAR(10) +
    '[ROLE_NAME] Performed by -[TEAM] - [TERRITORY] has created a new Project Request for Doctor [DOCTOR] and has invited you to participate. Please review and take action.'
);

GO



--Stored Procedures QUERY 
-- added by:  Muhammad Shoaib on 08th March 24 ---

CREATE PROCEDURE DD_SP_GetEmployeeData
    @EmployeeId INT
AS
    BEGIN
		SELECT vemployeeAll.EmpId, vemployeeAll.Name, vemployeeAll.Email, vemployeeAll.Mobile, vemployeeAll.Designation, vemployeeAll.city,tblEmpTeamsNew.TeamId,SS_Team.Name from vemployeeAll 
		left join tblEmpTeamsNew on tblEmpTeamsNew.EmpId = vemployeeAll.EmpId
		left join SS_RoleDesignationMapping on SS_RoleDesignationMapping.EmpId = vemployeeAll.EmpId
		left join SS_Team on SS_Team.TeamId = tblEmpTeamsNew.TeamId
		WHERE vemployeeAll.EmpId = @EmployeeId
    END
GO

CREATE PROCEDURE DD_SP_GetRoleDesignationData
    @DesignationId INT
AS
    BEGIN
        SELECT *
        FROM [dbo].[SS_RoleDesignationMapping]
        WHERE DsgIds = @DesignationId;
    END
GO

CREATE PROCEDURE DD_SP_GetUserData
    @UserId NVARCHAR(50),
    @Password NVARCHAR(50)
AS
    BEGIN
        SELECT * FROM [dbo].[Users] WHERE UserId = @UserId and Password = @Password;
    END
GO

CREATE PROCEDURE DD_SP_GetUserMappingData
    @UserId NVARCHAR(50)
AS
    BEGIN
        SELECT * FROM [dbo].[UserMapping] WHERE UserId = @UserId;
    END
GO
--added by : Muhammad Shoab on 12 March 2024---

CREATE PROCEDURE DD_SP_GetTerritoryNameByTeamId
@teamId varchar(50)
AS
    BEGIN
	    SELECT * FROM [dbo].[tblTerritoryMasterNew] WHERE TeamId = @teamId
    END
GO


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
GO

CREATE PROCEDURE DD_SP_GETSPODETAILS_USING_TERRITORYID
 @TerritoryId NVARCHAR(50)
AS
BEGIN
		SELECT *
        FROM tblTerritoryMasterNew AS t
        INNER JOIN tblTerritorySPODetailNew AS s
        ON t.TerritoryId = s.TerritoryID
        WHERE t.TerritoryId = @TerritoryId ;
END

GO


--added by : Muhammad Shoaib on 19 March 2024 


CREATE PROCEDURE DD_SP_GETPROJECTBYSTATUS
	@Status int 
AS
BEGIN
	select * from DAS_DD_Project where ProjectStatusId = @Status
END
GO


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
GO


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
GO


CREATE PROCEDURE DD_SP_GetPendingProjectsAtMyEnd
	@projectStatusId INT 
AS
	BEGIN
			Select P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID,  cp.ProductId as CP_ID ,
			cp.ProductName as CP_NAME, cp.Units as Units, tr.TerritoryName,
			p.SPO_Name, p.RequestCreatedOn, p.CustomerName,	p.CustomerSpeciality, p.CustomerCity, 
			SS_Product_Setup.Product, pr.Units, pr.Value, st.Name

			FROM DAS_DD_Project AS P

			LEFT JOIN DAS_DD_ProjProduct Pr ON  P.ProjectId = pr.ProjectId
			LEFT JOIN DAS_DD_ProjTeams Prt ON  p.ProjectId = Prt.FK_DAS_DD_ProjectId
			LEFT JOIN DAS_DD_CompetitorProduct cp ON  cp.ProductId = pr.ProductId And cp.projectId  = pr.ProjectId
			LEFT JOIN tblTerritoryMasterNew tr ON p.TerritoryId = tr.TerritoryId	
			LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
			LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
			LEFT JOIN SS_Team  St ON t.FK_TeamId= st.TeamId

			WHERE P.ProjectStatusId = @projectStatusId	
			And SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId)
			And SS_Product_Setup.ProductID = Pr.ProductId

	END;
GO






-- added by : Muhammad Shoaib on 25 March 2024


CREATE PROCEDURE DD_SP_UpdateProject
    @TerritoryId INT,
    @SPO_Name NVARCHAR(100),   
    @ProjectId INT
AS
BEGIN
    UPDATE DAS_DD_Project
    SET SPO_Name = @SPO_Name,
        TerritoryId = @TerritoryId      
    WHERE ProjectId = @ProjectId;
END;


GO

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
GO

CREATE PROCEDURE DD_SP_UpdateProjProduct
  @ProductId VARCHAR(50),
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
GO

CREATE PROCEDURE DD_SP_UpdateCompetitorProduct
    @NewProductId VARCHAR(50),
    @NewProductName VARCHAR(255),
    @NewUnits DECIMAL(18, 2),
    @NewProjectId INT
AS
BEGIN
    UPDATE DAS_DD_CompetitorProduct
    SET ProductId = @NewProductId,
        ProductName = @NewProductName,
        Units = @NewUnits,
        projectId = @NewProjectId
    WHERE Id = @NewProductId;
END;


GO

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
GO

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
GO



CREATE PROCEDURE DD_SP_InsertDASProjectForWeb
      @AcademicSpeciality NVARCHAR(100),
    @PlannedExecutionDate VARCHAR(100),
    @Honorarium DECIMAL(18, 2),
    @NoofMonths INT,
    @MonthlyInstallments DECIMAL(18, 2),
    @PaymentMode VARCHAR(10),
    @Beneficiary NVARCHAR(100),
    @Bankname NVARCHAR(100),
    @IBAN NVARCHAR(50),
    @TitleofAccount NVARCHAR(100),
    @ProjectId INT,
    @ProjectStatusId INT,
    @DsDuration NVARCHAR(7),
    @DASId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [PharmaCRM].[dbo].[DAS_DD_DASProject] (
        AcademicSpeciality, MonthYear , Honorarium, NoofMonths, MonthlyInstallments,
        PaymentMode, Beneficiary, Bankname, IBAN, TitleofAccount, ProjectId,
        ProjectStatusId, DsDuration 
    )
    VALUES (
        @AcademicSpeciality, @PlannedExecutionDate, @Honorarium, @NoofMonths, @MonthlyInstallments,
        @PaymentMode, @Beneficiary, @Bankname, @IBAN, @TitleofAccount, @ProjectId,
        @ProjectStatusId, @DsDuration 
    );
    SET @DASId = SCOPE_IDENTITY();
END
GO



CREATE PROCEDURE DD_SP_InsertTeamBudgetSummary
    @Budget DECIMAL,
    @BudgetApprovedDAS DECIMAL,
    @BudgetPendingDAS DECIMAL,
    @AddedOn DATETIME,
    @DataYear INT,
	@TeamID INT 
AS
BEGIN
    INSERT INTO DAS_DD_TeamBudgetSummary (Budget, BudgetApprovedDAS, BudgetPendingDAS, AddedOn, DataYear,TeamID) 
    VALUES (@Budget, @BudgetApprovedDAS, @BudgetPendingDAS, @AddedOn, @DataYear,@TeamID);
END
GO

create procedure DD_SP_GetUnitsAndRate
	@ProductId varchar(max)
As
BEGIN
	SELECT * FROM SS_Vw_Sales WHERE [3S ProductID] = @ProductId AND InvoiceDate = (SELECT MAX(InvoiceDate) FROM SS_Vw_Sales  WHERE [3S ProductID] = @ProductId);
END

GO

CREATE PROCEDURE DD_SP_GetTeamBudgetSummary
	@TeamID INT 
AS
BEGIN
    SELECT * FROM DAS_DD_TeamBudgetSummary WHERE TeamID = @TeamID
END

GO

-- added by : Muhammad Shoaib on 17 April 2024



CREATE PROCEDURE DD_SP_GetConsentFormPolicySummary
	@nsType int = 0
AS 
BEGIN

	IF @nsType = 0
	BEGIN
		
		SELECT das.DASId,t.TeamId, t.Name as TeamName ,tr.TerritoryId,tr.TerritoryName,das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium ,trans.DataEntryDateTime, cf.Refusal , em.Name, trans.DataEntryDateTime as RefusalDate
		,IsRefused
		FROM DAS_DD_DASProject das
		INNER JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN DAS_DD_InsertConsentPolicy cf  ON das.DASId = cf.DAS_ID AND das.ProjectStatusId = 3 AND cf.IsRefused = 1
		INNER JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		INNER JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

	END
	ELSE
	BEGIN

		SELECT das.DASId, das.SPO_Name, das.CustomerName,das.CustomerCity,das.TerritoryId,das.TeamId,t.Name as TeamName,tr.TerritoryName, das.Honorarium ,cf.UploadConsent
		,trans.DataEntryDateTime , em.Name,IsRefused

		FROM DAS_DD_DASProject das
		INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.UploadConsent IS NOT NULL)
		INNER JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
		INNER JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

	END
END

GO

CREATE PROCEDURE DD_SP_GetRateAndUnits
	@productId varchar(10)
AS
    BEGIN	
	  

 SELECT 
SUM(Units) as Units,
SUM(Rate) as Rate,
MONTH(InvoiceDate) as [Month],
YEAR(InvoiceDate) as [Year],
   SS_Product_Setup.ProductID,
   SS_Product_Setup.Product
FROM 
	SS_Vw_Sales
	LEFT JOIN 
	SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
WHERE 
	InvoiceDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 6, 0) 
	AND InvoiceDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
	AND [3S ProductID] = @productId
GROUP BY 
	MONTH(InvoiceDate), 
	YEAR(InvoiceDate), 
	SS_Product_Setup.Product,
	SS_Product_Setup.ProductID
UNION ALL
SELECT 
	0 AS Units,
	0 AS Rate,
	Null as [Month],
	Null AS [Year],
	ProductID,
	Product
FROM 
	SS_Product_Setup
WHERE 
	ProductID = @productId
	AND NOT EXISTS (
		SELECT 1
		FROM SS_Vw_Sales
		JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = SS_Vw_Sales.[3S ProductID]
		WHERE 
			InvoiceDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 6, 0) 
			AND InvoiceDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
			AND [3S ProductID] = @productId
	)
	AND FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID =@productId)
			
    END
GO


-- added by : Muhammad Areeb on 17 April 2024

CREATE PROCEDURE [dbo].[DD_SP_Update_AcademicService]
	@Id int = 0,
    @Description nvarchar(max) = '',
    @ApprovedBy nvarchar(max) = '',
    @ApprovedOn DATETIME
AS
BEGIN
    UPDATE DAS_DD_AcademicService
    SET Description = @Description,
        ApprovedBy = @ApprovedBy,
        ApprovedOn = @ApprovedOn
    WHERE Id = @Id;

    SELECT * FROM DAS_DD_AcademicService WHERE Id = @Id;
END
GO

CREATE PROCEDURE DD_SP_Delete_AcademicService
      @Id int
AS
	BEGIN
		Delete From DAS_DD_AcademicService
		Where Id = @Id
		Select 1 as IsDeleted
	END
GO

--added by : Muhammad Areeb on 18 April 2024
Create Procedure DD_Get_DesIdEmpAll
@EmpId int  = 0
AS
	BEGIN
			Select dsgId as DsgId From vEmployeeAll
			Where EmpId = @EmpId
	END
GO

Create Procedure DD_Get_TeamEmpAll
@DsgId int  = 0,
@TeamId int  = 0
AS
	BEGIN
			Select vEmployeeAll.EmpId , vEmployeeAll.Name , vEmployeeAll.dsgId as DsgId , vEmployeeAll.Designation , vEmployeeAll.Department as Team 
			From vEmployeeAll
			Left Join TblEmpTeamsNew on TblEmpTeamsNew.EmpId = vEmployeeAll.EmpId
			Where dsgId = @DsgId And TblEmpTeamsNew.TeamId = @TeamId
	END
GO


--added by : Muhammad Shoaib on 19 April 2024

CREATE PROCEDURE DD_SP_GetProductPrice
	@ProductID VARCHAR(10)
AS
	BEGIN
		SELECT *
		FROM SS_Product_Setup
		WHERE ProductID = @ProductID
		AND FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = @ProductID);
	END
GO





CREATE PROCEDURE DD_SP_InsertProjectForWeb
    @TerritoryId VARCHAR(50),
    @SPO_Name VARCHAR(100),  
    @DoctorCode VARCHAR(50),
    @Name VARCHAR(100),
    @Speciality VARCHAR(100),
    @City VARCHAR(200),
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @CreatedBy VARCHAR(50),
    @LastClosingMonth DATETIME = NULL,
    @TrackingRequest VARCHAR(50) = NULL,
    @RequestCreatedOn DATETIME,
    @TeamId INT,
    @TeamName VARCHAR(50),
	@UserRole VARCHAR(50),
    @ProjectId INT OUTPUT -- Added output parameter for ProjectId
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, CustomerCity, ProjectDuration, ProjectStatusId, CreatedBy, LastClosingMonth, TrackingRequest, RequestCreatedOn, TeamId, TeamName,UserRole)
    VALUES (@TerritoryId, @SPO_Name, @DoctorCode, @Name, @Speciality, @City, @ProjectDuration, @ProjectStatusId, @CreatedBy, @LastClosingMonth, @TrackingRequest, @RequestCreatedOn, @TeamId, @TeamName,@UserRole);

    SET @ProjectId = SCOPE_IDENTITY(); -- Assign the newly inserted ProjectId to the output parameter
END;
GO




--added by : Muhammad Shoaib on 25 April 2024



CREATE PROCEDURE DD_SP_InsertProject
(  
    @TerritoryId INT,
    @SPO_Name NVARCHAR(100),
    @CustomerName NVARCHAR(100),
    @CustomerCode NVARCHAR(50),
    @CustomerSpeciality NVARCHAR(100),
    @CustomerCity NVARCHAR(100),
    @LastClosingMonth DATETIME,
    @TrackingRequest NVARCHAR(100),
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @CreatedBy INT,
    @RequestCreatedOn DATETIME,	
	@UserRole VARCHAR(50),
	@TeamId INT,
    @ProjectId INT OUTPUT 
)
AS
BEGIN
    SET NOCOUNT ON;
	
	INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, LastClosingMonth, TrackingRequest, ProjectDuration, ProjectStatusId, CreatedBy, RequestCreatedOn,UserRole,TeamId)
    VALUES (@TerritoryId, @SPO_Name, @CustomerName, @CustomerCode, @CustomerSpeciality, @CustomerCity, @LastClosingMonth, @TrackingRequest, @ProjectDuration, @ProjectStatusId, @CreatedBy, @RequestCreatedOn,@UserRole,@TeamId);
	
	SET @ProjectId = SCOPE_IDENTITY();

END;

GO


CREATE PROCEDURE DD_SP_InsertCompetitorProduct

    @ProductId varchar(50),
    @ProductName NVARCHAR(100),
    @Units decimal(18,2),
    @ProjectId int  
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM DAS_DD_Project WHERE ProjectId = @ProjectId)
    BEGIN
        INSERT INTO DAS_DD_CompetitorProduct (ProductId, ProductName, Units, projectId)
        VALUES (@ProductId, @ProductName, @Units, @ProjectId);
    END
    ELSE
    BEGIN
        RAISERROR('Invalid ProjectId', 16, 1);
        RETURN;
    END
END;
GO



CREATE PROCEDURE DD_SP_GetPendingProjectsInMyTerritories
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(1,2,4,5,6,7)and t.FK_TeamId = @TeamId and p.CreatedBy = 'spo'
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

	END
	
GO

CREATE PROCEDURE DD_SP_GetPendingProjectsInMyTerritories_For_DSM
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(1,2,4,5,6,7)and t.FK_TeamId = @TeamId and (p.CreatedBy = 'spo' OR p.CreatedBy ='dsm')
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

	END
GO


CREATE PROCEDURE DD_SP_GetPendingProjectsInMyTerritories_For_SM
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(1,2,4,5,6,7)and t.FK_TeamId = @TeamId 
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

	END
GO


CREATE PROCEDURE DD_SP_GetApprovedProjects_For_SPO
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId = 3  AND t.FK_TeamId = @TeamId AND p.UserRole = 'spo' 
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

	END
GO

    
CREATE PROCEDURE DD_SP_GetApprovedProjects_For_DSM
As
BEGIN
	SELECT DISTINCT
    P.ProjectId, P.TerritoryId, tr.TerritoryName,
    P.SPO_Name, P.CustomerName,P.CustomerSpeciality, P.CustomerCity, P.RequestCreatedOn, P.CreatedBy,
	prs.ProductID, prs.Product, prod.ProjectId AS ProdProjectId, prod.Units, prod.Value,
    cmp.ProductId AS CmpProductId, cmp.ProductName AS CMP_NAME,cmp.Units AS CMP_UNITS, tm.Name AS TeamName, P.ProjectStatusId
FROM 
    DAS_DD_Project P
INNER JOIN 
    tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
INNER JOIN 
    DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
INNER JOIN 
    SS_Product_Setup prs ON prod.ProductId = prs.ProductID
INNER JOIN 
    DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
INNER JOIN 
    SS_Team tm ON t.FK_TeamId = tm.TeamId
INNER JOIN 
    DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
WHERE 
    P.ProjectStatusId IN (1, 3, 4, 5, 6, 7, 8) 
    AND (P.UserRole = 'dsm' OR P.UserRole = 'spo')
    AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

END
GO


CREATE PROCEDURE DD_SP_GetApprovedProjects_For_SM
@TeamId int
As
BEGIN
	select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
	,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId

	FROM DAS_DD_Project P
	JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
	JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
	JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
	JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
	JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
	LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

	WHERE p.ProjectStatusId = 3  AND t.FK_TeamId = @TeamId 
	AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

END
GO



CREATE PROCEDURE DD_SP_GetRejectProjects_For_SPO
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(8, 9, 10, 11, 12, 13) AND t.FK_TeamId = @TeamId  AND p.UserRole = 'spo' 
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

	END
GO


CREATE PROCEDURE DD_SP_GetRejectProjects_For_DSM
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(8, 9, 10, 11, 12, 13) AND t.FK_TeamId = @TeamId  AND (p.UserRole = 'spo' OR p.UserRole ='dsm')
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

END

GO

CREATE PROCEDURE DD_SP_GetRejectProjects_For_SM
	@TeamId int
	As
	BEGIN
		select P.ProjectId,p.TerritoryId,tr.TerritoryName, p.SPO_Name,p.CustomerName,p.CustomerSpeciality,p.CustomerSpeciality,p.CustomerCity,p.RequestCreatedOn,p.CreatedBy
		,prs.ProductID, prs.Product	,prod.ProjectId, prod.Units, prod.Value , cmp.ProductId, cmp.ProductName as CMP_NAME, cmp.Units as CMP_UNITS ,tm.Name,p.ProjectStatusId
	
		FROM DAS_DD_Project P
		JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		JOIN DAS_DD_ProjProduct prod ON p.ProjectId = prod.ProjectId
		JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
		JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
		JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
		LEFT JOIN  DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId

		WHERE p.ProjectStatusId IN(8, 9, 10, 11, 12, 13)and t.FK_TeamId = @TeamId 
		AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);

END
GO


--added by : Muhammad Shoaib on 30 April 2024

CREATE PROCEDURE DD_SP_GetEmployeeData_Against_Role
	@ntype int
AS
	BEGIN
		if(@ntype =1)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('District Sales Manager', 'Sales Manager', 'Business Unit Head', 'Product Manager', 'Team Head', 'Team Director');
		else if(@ntype=2)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Sales Manager', 'Business Unit Head', 'Product Manager', 'Team Head', 'Team Director');
		else if(@ntype=3)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Product Manager', 'Business Unit Head', 'Team Head', 'Team Director');
		else if(@ntype=4)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Business Unit Head', 'Team Head', 'Team Director');
		else if(@ntype=5)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Team Head', 'Team Director');		
		else if(@ntype=6)
			SELECT EmpId,Name,Email,Designation FROM vEmployeeAll
			WHERE Designation IN ('Team Director');		
	END
GO

--added by : Muhammad Areeb on 24 April 2024


Create Procedure Get_DAS_SP_ForWEB
@enDasFilter int = 0,
@statusId int
AS
	BEGIN
		IF @enDasFilter = 1
		BEGIN
			SELECT
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,				
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 				DAS_DD_DASProject ddp
			INNER JOIN 				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			
			Where prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
			AND ddp.ProjectStatusId = @statusId
		END
		ELSE IF @enDasFilter = 2
		BEGIN
			SELECT 
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 
				DAS_DD_DASProject ddp
			INNER JOIN 
				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 
				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 
				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 
				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 
				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 
				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 
				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN		
				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			WHERE 
				ddp.ProjectId IN (
					SELECT 
						FK_DAS_DD_ProjectId 
					FROM 
						DAS_DD_ProjTeams 
					GROUP BY 
						FK_DAS_DD_ProjectId 
					HAVING 
						COUNT(DISTINCT FK_TeamId) = 1
				) And  prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) 
				And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
		END
		ELSE
		BEGIN
			SELECT 
				ddp.DasId, 
				ddp.ProjectId,
				prj.RequestCreatedOn AS CreatedOn,
				ddp.ProjectStatusId AS ApprovalStatus,
				pp.ProductId, pp.SalesLastSixMonthsValue,
				prj.UserRole AS CreatedRole,
				vEmployeeAll.Name as CreatedBy,
				tmn.TerritoryName AS Territory,
				prj.TeamName AS Team,
				vEmployeeAll.Active as CreaterEmployeeStatus,
				prj.CustomerName AS Doctor,
				prj.CustomerCity AS City,
				ddp.AcademicSpeciality AS AcademicService,
				ddp.Honorarium,
				ddp.NoofMonths AS NoOfInstallement,
				ddp.MonthlyInstallments,
				ddp.DsDuration AS DASDuration,
				prod.Product AS Product,
				med.SalesShare AS TeamShare,
				lastEmp.Name as LastApprovedBy ,
				trans.DataEntryDateTime as LastApprovedOn,
				ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
			FROM 
				DAS_DD_DASProject ddp
			INNER JOIN 
				DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
			INNER JOIN 
				tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
			INNER JOIN 
				vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
			INNER JOIN 
				DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
			INNER JOIN 
				SS_Product_Setup prod ON pp.ProductId = prod.ProductID
			INNER JOIN 
				DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
			INNER JOIN 
				vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
			INNER JOIN				DAS_DD_ProjMedical  med On prj.ProjectId = med.ProjectId 
			WHERE 
				ddp.ProjectId IN (
					SELECT 
						FK_DAS_DD_ProjectId 
					FROM 
						DAS_DD_ProjTeams 
					GROUP BY 
						FK_DAS_DD_ProjectId 
					HAVING 
						COUNT(DISTINCT FK_TeamId) > 1
				) And  prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup)
				And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)
		END	
	END
GO



Create Procedure [dbo].[ApprovedOrReject_DAS_SP_ForWEB]
@ProjectStatus int,
@DasId int, 
@EmpId int, 
@EmpRole varchar(50)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			Declare @ProjectId int
			Set @ProjectId = (Select ProjectId From DAS_DD_DASProject)

			Update DAS_DD_DASProject
			Set ProjectStatusId = @ProjectStatus
			Where DASId = @DasId

			Update DAS_DD_Project
			Set ProjectStatusId = @ProjectStatus
			Where ProjectId = @ProjectId

			Insert DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@DasId , @EmpId , GETDATE() , @EmpRole , @ProjectStatus , 1)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


Create Procedure [dbo].[Get_UserWiseDAS_SP_ForWEB]
@EmpId int
AS 
BEGIN
	SELECT 
	ddp.DasId, 
	ddp.ProjectId, 
	ddp.CreatedOn,
	ddp.ProjectStatusId AS ApprovalStatus,
	pp.ProductId,
	prj.UserRole AS CreatedRole,
	vEmployeeAll.Name as CreatedBy,
	tmn.TerritoryName AS Territory,
	prj.TeamName AS Team,
	vEmployeeAll.Active as CreaterEmployeeStatus,
	prj.CustomerName AS Doctor,
	prj.CustomerCity AS City,
	ddp.AcademicSpeciality AS AcademicService,
	ddp.Honorarium,
	ddp.NoofMonths AS NoOfInstallement,
	ddp.MonthlyInstallments,
	prj.ProjectDuration AS DASDuration,
	prod.Product AS Product,
	lastEmp.Name as LastApprovedBy ,
	trans.DataEntryDateTime as LastApprovedOn,
	ROW_NUMBER() OVER (PARTITION BY ddp.DasId ORDER BY ddp.CreatedOn DESC) AS rn
FROM 
	DAS_DD_DASProject ddp
INNER JOIN 
	DAS_DD_Project prj ON ddp.ProjectId = prj.ProjectId
INNER JOIN 
	tblTerritoryMasterNew tmn ON tmn.TerritoryId = prj.TerritoryId
INNER JOIN 
	DAS_DD_ProjProduct pp ON pp.ProjectId = ddp.ProjectId
INNER JOIN 
	vEmployeeAll  ON vEmployeeAll.EmpId = prj.CreatedBy
INNER JOIN 
	SS_Product_Setup prod ON pp.ProductId = prod.ProductID
INNER JOIN 
	DAS_DD_TransactionLogTAB trans ON trans.Code = ddp.DASId
INNER JOIN 
	vEmployeeAll lastEmp ON lastEmp.EmpId = trans.EmpId
WHERE prod.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup) And trans.DataEntryDateTime = (Select Max(DataEntryDateTime) From DAS_DD_TransactionLogTAB Where Code = trans.Code)

AND trans.EmpId = @EmpId AND trans.FormId = 2 AND ddp.ProjectStatusId IN (3,8,9,10,11,12,13)


END
GO


CREATE PROCEDURE DD_SP_InsertDASProject
    @TerritoryId INT,
    @SPO_Name NVARCHAR(100),
    @DoctorName NVARCHAR(100),
    @DoctorCode INT,
    @DoctorSpeciality NVARCHAR(100),
    @DoctorCity NVARCHAR(100),
    @PendingCount INT,
    @ApprovedCount INT,
    @AcademicSpeciality NVARCHAR(100),
    @PlannedExecutionDate DATE,
    @Honorarium DECIMAL(18, 2),
    @NoofMonths INT,
    @MonthlyInstallments DECIMAL(18, 2),
    @Beneficiary INT, 
    @PaymentMode INT, 
    @Bankname NVARCHAR(100),
    @IBAN NVARCHAR(50),
    @TitleofAccount NVARCHAR(100),
    @CreatedBy NVARCHAR(100),
    @ProjectStatusId INT,
    @CreatedOn DATETIME,
    @ProjectId INT,
	@TeamId INT ,
    @DASID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_DASProject (
        TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, PendingCount, ApprovedCount, AcademicSpeciality, PlannedExecutionDate, 
        Honorarium, NoofMonths, MonthlyInstallments, Beneficiary, PaymentMode, Bankname, IBAN, TitleofAccount, CreatedBy, ProjectStatusId, CreatedOn, ProjectId, TeamId
    )
    VALUES (
        @TerritoryId, @SPO_Name, @DoctorName, @DoctorCode, @DoctorSpeciality, @DoctorCity, @PendingCount, @ApprovedCount, @AcademicSpeciality, @PlannedExecutionDate, 
        @Honorarium, @NoofMonths, @MonthlyInstallments, @Beneficiary, @PaymentMode, @Bankname, @IBAN, @TitleofAccount, @CreatedBy, @ProjectStatusId, @CreatedOn, @ProjectId, @TeamId
    );

    SET @DASID = SCOPE_IDENTITY();

END
GO

Create Procedure [dbo].[DD_SP_PoliciesMasterOrDetail]
	@PoliciesId int ,
	@Settings nvarchar(Max) ,
	@DataEntryEditUserId int 
	AS
		BEGIN
			IF Exists (Select * From DAS_DD_PoliciesDetailTAB Where PolicyId = @PoliciesId)
			BEGIN
				Update DAS_DD_PoliciesDetailTAB 
				Set Settings = @Settings , DataEntryEditDateTime = GETDATE() , DataEntryEditUserId = @DataEntryEditUserId
				Where PolicyId = @PoliciesId
				Select 1 as UpdateSuccess
			END
			ELSE
			BEGIN
				Insert DAS_DD_PoliciesDetailTAB (PolicyId , Settings , DataEntryEditUserId , DataEntryEditDateTime)
				Values (@PoliciesId , @Settings , @DataEntryEditUserId , GETDATE())
				Select 1 as SaveSuccess
			END
		END
GO

Create	Procedure [dbo].[DD_SP_GetPoliciesMasterOrDetail]
@PolicyId int
AS
BEGIN
	Select pol.Settings, emp.Name, pol.DataEntryEditDateTime From DAS_DD_PoliciesDetailTAB pol
	JOIN vEmployeeAll emp ON pol.DataEntryEditUserId = emp.EmpId
	Where PolicyId = @PolicyId
END
GO

Create Procedure DD_SP_GetEmployeeFromEMPCODE
@EmpCode varchar(250) = ''
AS
BEGIN
	Select EmpCode , [Name] as EmpName From vEmployeeAll
	Where EmpCode = @EmpCode
END
Go

Create Procedure DD_SP_GetAllFiscalYears
AS
BEGIN
	Select  (CONVERT(varchar(100), FiscalYearFromDate  , 103) + ' - ' + CONVERT(varchar(100), FiscalYearToDate  , 103)) as AnnualYear From SS_FiscalYear
END
Go


CREATE PROCEDURE DD_SP_InsertProjProduct
    @ProjectId INT,
    @ProductId VARCHAR(100),
    @Units DECIMAL(18, 2), 
    @Value DECIMAL(18, 2),
    @SalesLastSixMonthsValue DECIMAL(18, 2) NULL,
    @ProductIdOutput INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_ProjProduct (ProjectId, ProductId, Units, Value,SalesLastSixMonthsValue)
    VALUES (@ProjectId, @ProductId, @Units, @Value,@SalesLastSixMonthsValue);

    SET @ProductIdOutput = SCOPE_IDENTITY(); 
END
GO


CREATE PROCEDURE DD_SP_UpdateDAS
(
    @DASId INT,
    @AcademicSpeciality NVARCHAR(MAX),
    @PlannedExecutionDate DATE,
    @Honorarium DECIMAL,
    @MonthlyInstallments INT,
    @PaymentMode INT,
    @Beneficiary NVARCHAR(MAX),
    @Bankname NVARCHAR(MAX),
    @IBAN NVARCHAR(MAX),
    @TitleofAccount NVARCHAR(MAX)
)
AS
BEGIN
    UPDATE DAS_DD_DASProject 
    SET 
        AcademicSpeciality = @AcademicSpeciality,
        PlannedExecutionDate = @PlannedExecutionDate,
        Honorarium = @Honorarium,
        MonthlyInstallments = @MonthlyInstallments,
        PaymentMode = @PaymentMode,
        Beneficiary = @Beneficiary,
        Bankname = @Bankname,
        IBAN = @IBAN,
        TitleofAccount = @TitleofAccount
    WHERE 
        DASId = @DASId;
END;
GO


--added by Muhammad Shoaib On 09-May-2024
CREATE PROCEDURE DD_SP_GetDASPendingInMyTerritories
	@TeamId INT
AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
		das.DASId, t.TerritoryName, pro.SPO_Name, pro.RequestCreatedOn, 
		pro.CustomerName, pro.CustomerSpeciality, pro.CustomerCity, 
		tm.Name AS TeamName, das.AcademicSpeciality, das.Honorarium, 
		das.Beneficiary, das.PaymentMode,das.IBAN,das.TitleofAccount,das.Bankname, v.Vendorname, v.Amount, 
		v.IsRecommended

	FROM 
		DAS_DD_DASProject das 
	INNER JOIN 
		DAS_DD_Project pro ON das.DASId = pro.ProjectId
	INNER JOIN 
		DAS_DD_DASVendorQuotation v ON das.DASId = v.DASId 
	INNER JOIN 
		tblTerritoryMasterNew t ON pro.TerritoryId = t.TerritoryId
	INNER JOIN 
		SS_Team tm ON pro.TeamId = tm.TeamId
	WHERE 
		das.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
		AND pro.TeamId = @TeamId;
END;
GO


create procedure [dbo].[DD_SP_ACADEMICSERVICE]
as
begin
	set nocount on;
	select *
	from [PharmaCRM].[dbo].[DAS_DD_AcademicService] as d
	inner join [Security].[dbo].[Users] as u on d.ApprovedBy = u.UserID
	order by d.Description
end;
GO


CREATE PROCEDURE [dbo].[DD_SP_GETTeams]
AS
BEGIN   
    SELECT * FROM SS_Team;
END;
GO


--added by Muhammad Shoaib On 13-May-2024

CREATE PROCEDURE DD_SP_DelegateTask_For_Consent
    @UploadConsent NVARCHAR(MAX) = NULL,
    @Refusal NVARCHAR(MAX) = NULL,
	@EmpId INT ,
    @PersonName NVARCHAR(MAX),
    @Designation NVARCHAR(MAX) ,
	@DasId INT
AS
BEGIN
    INSERT INTO DAS_DD_InsertConsentPolicy (UploadConsent, Refusal, EmpId, PersonName, Designation,DAS_ID)
    VALUES (@UploadConsent, @Refusal, @EmpId , @PersonName, @Designation,@DasId);
END

GO

--added by Safra on 14-May-24
CREATE PROCEDURE DD_SP_GetDoctorsConsentRefusal
AS
    BEGIN
		Select P.DASId, (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, ApprovedOn = getDate(), P.Honorarium, P.CustomerName, P.CustomerSpeciality, B.Brick ,
		P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
		C.Refusal ,(select Name from vEmployeeAll Where EmpId = C.AcknowledgedBy) as AcknowledgedBy , C.AcknowledgedOn

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId

LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID

LEFT JOIN DAS_DD_InsertConsentPolicy C ON P.DASId = C.DAS_ID
WHERE C.Refusal IS NOT NULL AND C.Refusal <> '' AND C.AcknowledgedBy IS NULL

    END
GO

CREATE PROCEDURE DD_SP_GetApprovedDoctorsConsentRefusal 
	@userId INT
AS
BEGIN
		Select P.DASId,  (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, ApprovedOn = getDate(), P.Honorarium, P.CustomerName, P.CustomerSpeciality, B.Brick ,
		P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
		C.Refusal , (select Name from vEmployeeAll Where EmpId =  C.AcknowledgedBy) as AcknowledgedBy, C.AcknowledgedOn

		FROM DAS_DD_DASProject AS P 
		LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
		LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
		LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
		LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID
		LEFT JOIN DAS_DD_InsertConsentPolicy C ON P.DASId = C.DAS_ID

	Where C.AcknowledgedBy = @userId;
END
GO

CREATE PROCEDURE DD_SP_UpdateAcknowledgementDoctorConsent
	@AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT
AS
BEGIN
  UPDATE DAS_DD_InsertConsentPolicy 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE DAS_ID = @DASId;
END
GO

CREATE PROCEDURE DD_SP_GetDoctorsProofOfReceiptRefusal
AS
BEGIN

WITH BrickData AS (
    SELECT 
        PM.ProjectId,
        B.BrickID,
        B.Brick
    FROM DAS_DD_ProjMedical AS PM
    LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
    LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID
),
ProjectDetails AS (
    SELECT 
        P.DASId,
        (SELECT Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy, 
        GETDATE() AS ApprovedOn, 
        P.Honorarium, 
        DP.CustomerName, 
        DP.CustomerSpeciality,
        STUFF((
            SELECT ', ' + B.Brick
            FROM BrickData AS B
            WHERE B.ProjectId = P.ProjectId
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
        DP.CustomerCity,
        (C.PersonName + ' (' + C.Designation + ') ') AS ResponsibleIndividualforProofofReceipt,
        C.Refusal,
        (SELECT Name FROM vEmployeeAll WHERE EmpId = C.AcknowledgedBy) AS AcknowledgedBy, 
        C.AcknowledgedOn,
        CASE 
            WHEN P.NoOfMonths > 1 THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsMultiple,
        ROW_NUMBER() OVER (PARTITION BY P.DASId ORDER BY (SELECT NULL)) AS RowNum
    FROM DAS_DD_DASProject AS P 
    LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
)
SELECT 
    DASId, CreatedBy, ApprovedOn, Honorarium, CustomerName, CustomerSpeciality,
    Brick, CustomerCity, ResponsibleIndividualforProofofReceipt, Refusal,
    AcknowledgedBy, AcknowledgedOn, IsMultiple
FROM ProjectDetails
WHERE 
    Refusal IS NOT NULL 
    AND Refusal <> '' 
    AND (IsMultiple = 0 OR (IsMultiple = 1 AND AcknowledgedBy IS NULL AND RowNum = 1))
	AND AcknowledgedBy IS NULL
END
GO


CREATE PROCEDURE DD_SP_GetApprovedDoctorsProofOfRecepitRefusal
	@userId INT
AS
BEGIN
Select P.DASId,  (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, ApprovedOn = getDate(), P.Honorarium, P.CustomerName, P.CustomerSpeciality, B.Brick ,
P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
C.Refusal , (select Name from vEmployeeAll Where EmpId = C.AcknowledgedBy) as AcknowledgedBy , C.AcknowledgedOn

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.AcknowledgedBy = @userId;
END
GO

CREATE PROCEDURE DAS_SP_UpdateAcknowledgementProofOfReceiptPolicy 
    @AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT
AS
BEGIN
UPDATE DAS_DD_InsertProofOfReceipt 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE DAS_ID = @DASId;
END
GO

CREATE PROCEDURE DD_SP_GetClosingDAS 
AS
BEGIN
Select P.DASId,  P.CreatedBy,P.CreatedOn, E.Active, DP.UserRole, DP.TeamName,DP.CustomerName,DP.CustomerCity, B.Brick , P.AcademicSpeciality,
 P.Honorarium, (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) as Salestarget, P.DsDuration,
 (SELECT DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE())) AS DurationPassed,DP.TrackingRequest,
 (SELECT Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP(1) EmpId FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC )) as ApprovedBy,
 (Select TOP(1) DataEntryDateTime From DAS_DD_TransactionLogTAB Where code = P.DASId and Status = 3 Order by DataEntryDateTime DESC ) as ApprovedOn
 , P.ClosedBy, P.ClosedOn, P.ClosingReason, P.IsDASClosed, 
 (Select TerritoryName from tblTerritoryMasterNew Where TerritoryId = P.TerritoryId) as Territory,
 DP.CustomerCode,  (SELECT STRING_AGG(SP.Product, ', ') 
     FROM DAS_DD_ProjProduct AS PP 
     JOIN SS_Product_Setup AS SP ON PP.ProductId = SP.ProductId 
     WHERE PP.ProjectId = P.ProjectId) AS ProductNames

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN  DAS_DD_ProjProduct AS PP ON PP.ProjectId = P.ProjectId
LEFT JOIN  vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID
END
GO

CREATE PROCEDURE DAS_SP_UpdateClosingDAS
    @ClosedOn datetime,
    @ClosedBy NVARCHAR(50),   
    @ClosingReason NVARCHAR(MAX),   
	@IsDASClosed bit,
    @DASId INT
AS
BEGIN
UPDATE DAS_DD_DASProject 
    SET ClosedOn = @ClosedOn,
        ClosedBy = @ClosedBy,
		IsDASClosed = @IsDASClosed,
		ClosingReason = @ClosingReason
    WHERE DASId = @DASId;
END
GO

CREATE TABLE DAS_DD_DASVerificationTable
(
    DAS_ID INT,
    VerificationDoneby NVARCHAR(255) NULL,
    VerificationDoneon DATETIME NULL,
    VerficationOutcome NVARCHAR(255) NULL,
    VerfierRemark NVARCHAR(MAX) NULL,
    NotToBeVerified BIT DEFAULT 0
);
GO

CREATE PROCEDURE DD_SP_DASVerificationListing
	@LastRole NVARCHAR(50)
AS
BEGIN


;WITH LatestPOR AS (
    SELECT 
        DAS_ID,
        EmpId,
        UploadConsent,
        UploadedOn,
        ROW_NUMBER() OVER (PARTITION BY DAS_ID ORDER BY UploadedOn DESC) AS RowNum
    FROM DAS_DD_InsertProofOfReceipt
)
SELECT 
    P.DASId,
    P.IsDASClosed AS IsDasClosed,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
    DP.RequestCreatedOn AS CreatedOn,
    DP.CustomerName,
    DP.CustomerCity, 
    B.Brick, 
    P.AcademicSpeciality,
    P.Honorarium, 
    DP.TeamName,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SPO' AND Code = P.DASId AND FormId = 2)) AS SPO,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'DSM' AND Code = P.DASId AND FormId = 2)) AS DSM,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SM' AND Code = P.DASId AND FormId = 2)) AS SM,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'BUH' AND Code = P.DASId AND FormId = 2)) AS BUH,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamHead' AND Code = P.DASId AND FormId = 2)) AS TeamHead,
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamDirector' AND Code = P.DASId AND FormId = 2)) AS TeamDirector,
    (CONVERT(VARCHAR(10),(select count(*) UploadConset from DAS_DD_InsertProofOfReceipt where DAS_ID = P.DASId)) +' /'+  CONVERT(VARCHAR(10), p.NoofMonths ))as UploadConsent,
	(SELECT Name FROM vEmployeeAll WHERE EmpId = LatestPOR.EmpId ) AS uploadedBy,
    LatestPOR.UploadedOn, 
	( 
    CONVERT(VARCHAR(10), (select count(*) 
                          from DAS_DD_InsertProofOfReceipt 
                          where DAS_ID = P.DASId 
                           AND UploadConsent IS NOT NULL)) 
    + ' /' 
    + CONVERT(VARCHAR(10), p.NoofMonths) 
	) as digitalSignature,
    DV.VerificationDoneon, 
    (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DV.VerificationDoneby) AS VerificationDoneby, 
    DV.VerficationOutcome, 
    DV.VerfierRemark, 
    DV.NotToBeVerified,
    (SELECT TOP 1 DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Code = P.DASId AND EmpRole ='DSM' AND Status = 3 AND FormId = 2) AS DasApprovedDate,
    (SELECT COUNT(UploadConsent) FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = P.DASId AND Refusal IS NULL) AS UploadConsentCount
FROM 
    DAS_DD_DASProject AS P 
LEFT JOIN 
    DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN 
    LatestPOR ON LatestPOR.DAS_ID = P.DASId AND LatestPOR.RowNum = 1
LEFT JOIN 
    DAS_DD_DASVerificationTable AS DV ON DV.DAS_ID = P.DASId
LEFT JOIN 
    DAS_DD_ProjProduct AS PP ON PP.ProjectId = P.ProjectId
LEFT JOIN 
    DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN 
    SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN 
    SS_Brick AS B ON B.BrickID = R.BrickID
WHERE 
    P.DASId IN (SELECT Code FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'DSM' AND Status = 3 AND FormId = 2);

END
GO


CREATE PROCEDURE DD_SP_UpdateDASVerification
    @DASId INT,
    @VerificationDoneby NVARCHAR(255),
    @VerificationDoneon DATETIME,
    @VerficationOutcome NVARCHAR(255) = NULL, 
    @VerfierRemark NVARCHAR(MAX) = NULL,     
    @NotToBeVerified BIT
AS
BEGIN
    INSERT INTO DAS_DD_DASVerificationTable (DAS_ID, VerificationDoneby, VerificationDoneon, VerficationOutcome, VerfierRemark, NotToBeVerified)
    VALUES (@DASId, @VerificationDoneby, @VerificationDoneon, @VerficationOutcome, @VerfierRemark, @NotToBeVerified)
END
GO
--added by : Muhammad Shoaib On 14 May 2024


CREATE PROCEDURE DD_SP_GetDASProjectDetails 
AS
BEGIN
    SET NOCOUNT ON;
		SELECT 
			das.DASId, das.SPO_Name, das.CustomerName,
			das.CustomerCity,    das.TerritoryId,    das.TeamId,
			t.Name AS TeamName,    tr.TerritoryName,     das.Honorarium, 
			MAX(trans.DataEntryDateTime) AS DataEntryDateTime,     das.TitleofAccount,    das.Beneficiary,    das.PaymentMode
		FROM 
			DAS_DD_DASProject das
		INNER JOIN 
			SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN 
			tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN 
			DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code And trans.Status = 3 aNd trans.FormId = 2
		INNER JOIN 
			vEmployeeAll em ON trans.EmpId = em.EmpId
		WHERE 
			das.ProjectStatusId = 3 
			AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId)
		GROUP BY 
			das.DASId, das.SPO_Name, das.CustomerName, das.CustomerCity, das.TerritoryId, das.TeamId, t.Name, tr.TerritoryName, das.Honorarium, das.TitleofAccount, das.Beneficiary,das.PaymentMode
		ORDER BY 
			das.DASId ASC;
END
GO







--added by : Muhammad Shoaib On 15 May 2024

CREATE Procedure DD_SP_InsertProofofReceipt	
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Upload NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt(UploadConsent, DAS_ID, UploadedOn) VALUES(@Upload, @DasId, GETDATE())

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , GETDATE() , @EmpRole, @StatusId , 5)
			
			
			IF(@ntype = 1)
				EXEC DD_SP_GETPENDINGPOR 
			ELSE
				EXEC DD_SP_GETPENDINGMULTIPOR

			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


--added by : Muhammad Shoaib On 16 May 2024


CREATE Procedure [dbo].[DD_SP_InsertRefusalPOR]
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@refusal NVARCHAR(MAX),
@ntype INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @porId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt(Refusal, DAS_ID, UploadedOn, IsRefused) VALUES(@refusal, @DasId, GETDATE(),1)

			 SET @porId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@porId , @EmpId , GETDATE() , @EmpRole, @StatusId , 5)
			
			IF(@ntype = 1)
				EXEC DD_SP_GETPENDINGPOR 
			ELSE
				EXEC DD_SP_GETPENDINGMULTIPOR


			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO




Create Procedure DD_SP_InsertDelegateTaskPOR
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@PersonName VARCHAR(50),
@ntype INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @PorId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt (EmpId, PersonName, Designation, DAS_ID) VALUES (@EmpId, @PersonName, @EmpRole, @DasId)
			
			SET @PorId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@PorId , @EmpId , GETDATE() , @EmpRole, @StatusId , 5)

			IF(@ntype = 1)
				EXEC DD_SP_GETPENDINGPOR 
			ELSE
				EXEC DD_SP_GETPENDINGMULTIPOR


			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO



Create Procedure DD_SP_InsertConsentUpload
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Upload NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertConsentPolicy(UploadConsent, DAS_ID, UploadedOn) VALUES(@Upload, @DasId, GETDATE())

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , GETDATE() , @EmpRole, @StatusId , 3)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO



Create Procedure [dbo].[DD_SP_InsertConsentRefusal]
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Refusal NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertConsentPolicy(Refusal, DAS_ID , UploadedOn ,IsRefused) VALUES(@Refusal, @DasId, GETDATE(), 1)

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , GETDATE() , @EmpRole, @StatusId , 3)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO




Create Procedure [dbo].[DD_SP_InsertConsentRefusal]
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Refusal NVARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertConsentPolicy(Refusal, DAS_ID , UploadedOn ,IsRefused) VALUES(@Refusal, @DasId, GETDATE(), 1)

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , GETDATE() , @EmpRole, @StatusId , 3)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


Create Procedure DD_SP_InsertDelegateTaskConsent
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@PersonName VARCHAR(50)

AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @ConstId INT
			INSERT INTO DAS_DD_InsertConsentPolicy(EmpId, PersonName, Designation, DAS_ID) VALUES (@EmpId, @PersonName, @EmpRole, @DasId)
			
			SET @ConstId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@ConstId , @EmpId , GETDATE() , @EmpRole, @StatusId , 3)
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


CREATE PROCEDURE DD_SP_GetProofOfReceiptData
@ProofType INT 
AS
BEGIN
    -- Add debugging message
    PRINT 'ProofType: ' + CAST(@ProofType AS VARCHAR(10));

    IF @ProofType = 1
    BEGIN
        PRINT 'Executing ProofType 1 Query';
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium, trans.DataEntryDateTime, por.uploadedOn, por.UploadConsent AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 0
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId 
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code
        WHERE 
            das.ProjectStatusId = 3;
    END
    ELSE
    BEGIN
        PRINT 'Executing ProofType 2 Query';
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium, trans.DataEntryDateTime, por.uploadedOn, por.Refusal AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 1
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId 
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code
        WHERE 
            das.ProjectStatusId = 3;
    END
END
GO



--added by : Muhammad Shoaib On 20 May 2024

CREATE PROCEDURE DD_SP_GETSINGLEUNDERPERFORMING
AS
BEGIN
	SELECT DISTINCT
		pr.ProjectId,    pr.TeamId,    t.Name AS TeamName,    pr.TerritoryId,    ter.TerritoryName,    pr.SPO_Name,    pr.CustomerCode,    pr.CustomerName,
		pr.CustomerSpeciality,    pr.CustomerCity,    pro.ProductId,    pro.Units,    pro.Value,    das.Honorarium,    das.AcademicSpeciality,    pr.RequestCreatedOn ,
		cm.Id, cm.Comment, cm.AddedBy,  emp1.Name, cm.AddedOn, cm.Attachment, rcm.Id AS ReplyId, rcm.Comment AS ReplyComment , rcm.AddedBy AS ReplyAddedby, rcm.AddedOn AS ReplyAddedOn, emp2.Name AS ReplyAddedBy
	
	FROM    DAS_DD_Project pr
		INNER JOIN     DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
		INNER JOIN     DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
		INNER JOIN     SS_TEAM t ON pr.TeamId = t.TeamId
		INNER JOIN     tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
		LEFT JOIN	   DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
		LEFT JOIN      DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID 		
		LEFT JOIN      vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
		LEFT JOIN      vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
	WHERE
		pr.ProjectId IN (
			SELECT pr.ProjectId
			FROM DAS_DD_Project pr
			INNER JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId 
			WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
			GROUP BY pr.ProjectId
			HAVING COUNT(team.Fk_TeamId)  = 1
		);
END
GO






CREATE PROCEDURE [dbo].[DD_SP_GETMULTIUNDERPERFORMING]
AS
BEGIN			
		WITH ProjectDetails AS (
			SELECT 
				p.ProjectId, p.TeamId, t.Name as TeamName, p.TerritoryId, ter.TerritoryName, p.SPO_Name, p.CustomerCode, p.CustomerName,
				p.CustomerSpeciality, p.CustomerCity, pro.ProductId, pro.Units, pro.Value, cm.Id, cm.Comment, cm.AddedBy, emp1.Name, cm.AddedOn, cm.Attachment,
				rcm.Id as ReplyCommentId, rcm.Comment as ReplyComment, rcm.AddedBy as ReplyCommentEmpId, rcm.AddedOn as ReplyAddedOn, emp2.Name as ReplyAddedByName,
				das.Honorarium,				das.AcademicSpeciality,				ROW_NUMBER() OVER (PARTITION BY p.ProjectId ORDER BY p.ProjectId) AS rn
				FROM 
					DAS_DD_Project p
				LEFT JOIN DAS_DD_ProjProduct pro ON p.ProjectId = pro.ProjectId
				LEFT JOIN DAS_DD_DASProject das ON p.ProjectId = das.ProjectId
				LEFT JOIN SS_TEAM t ON p.TeamId = t.TeamId
				LEFT JOIN tblTerritoryMasterNew ter ON p.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pro.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
				LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
				LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
				WHERE 
					p.ProjectId IN (
						SELECT pt.FK_DAS_DD_ProjectId
						FROM DAS_DD_ProjTeams pt
						INNER JOIN DAS_DD_Project p ON p.ProjectId = pt.FK_DAS_DD_ProjectId
						WHERE p.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
						GROUP BY pt.FK_DAS_DD_ProjectId
						HAVING COUNT(pt.Fk_TeamId) > 1
					)
			)
			SELECT 
				ProjectId, TeamId, TeamName, TerritoryId, TerritoryName, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, CustomerCity,ProductId, Units, Value,
				Honorarium, AcademicSpeciality, Id, Comment, AddedBy, Name, AddedOn, Attachment, ReplyCommentId, ReplyComment, ReplyCommentEmpId, ReplyAddedOn, ReplyAddedByName
			FROM ProjectDetails
			WHERE rn = 1
			ORDER BY ProjectId;
END
GO







--added by : Muhammad Shoaib On 21 May 2024
Create Procedure DD_SP_InsertUnderperformingComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@UserRole VARCHAR(50),
@ProjectId INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			INSERT INTO DAS_DD_InsertUnderperformingComment(Comment, AddedOn, AddedBy, ProjectId, UserRole) VALUES (@Comment, GETDATE() , @AddedBy,@ProjectId, @UserRole)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


CREATE Procedure DD_SP_InsertProofofReceipt
@StatusId INT,
@DasId INT, 
@EmpId INT, 
@EmpRole VARCHAR(50),
@Upload NVARCHAR(MAX),
@ntype INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY
			DECLARE @constId INT
			INSERT INTO DAS_DD_InsertProofOfReceipt(UploadConsent, DAS_ID, UploadedOn) VALUES(@Upload, @DasId, GETDATE())

			 SET @constId = SCOPE_IDENTITY();

			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@constId , @EmpId , GETDATE() , @EmpRole, @StatusId , 5)
			
			IF(@ntype = 1)
				EXEC DD_SP_GETPENDINGPOR 
			ELSE
				EXEC DD_SP_GETPENDINGMULTIPOR

			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END 
GO;

--added by : Safra On 22 May 2024
CREATE PROCEDURE DD_SP_GetDASTeamDetails
    @TeamId INT = NULL,
    @Year INT = NULL
AS
BEGIN
    SELECT 
        das.DASId, 
        das.TeamId, 
        das.Honorarium, 
        (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) AS TotalSalesTarget,
        (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) AS SalesAchieved,
        CASE 
            WHEN (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) > 0 
            THEN ROUND(
                (
                    (SELECT SUM(Value) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId) * 100.0 /
                    (SELECT SUM(SalesLastSixMonthsValue) FROM DAS_DD_ProjProduct WHERE ProjectId = PP.ProjectId)
                ), 0
            )
            ELSE NULL 
        END AS SalesAchievedPercentage,
        das.DsDuration,
        CASE 
            WHEN ISNUMERIC(SUBSTRING(das.DsDuration, 1, 2)) = 1 THEN 
                CAST(SUBSTRING(das.DsDuration, 1, 2) AS INT)
            ELSE 
                NULL 
        END AS Month,
        DATEDIFF(month, P.RequestCreatedOn, GETDATE()) AS MonthsPassed,
        CASE 
            WHEN ISNUMERIC(SUBSTRING(das.DsDuration, 1, 2)) = 1 THEN 
                ROUND((CAST(SUBSTRING(das.DsDuration, 1, 2) AS INT) * 100.0 / 12), 0)
            ELSE 
                NULL 
        END AS DurationPercentage,
		P.TrackingRequest as Approvedon
    FROM 
        DAS_DD_Project P 
    INNER JOIN 
        DAS_DD_DASProject das ON das.ProjectId = P.ProjectId 
    INNER JOIN 
        DAS_DD_ProjProduct PP ON das.ProjectId = PP.ProjectId 
    WHERE 
        (@TeamId IS NULL OR das.TeamId = @TeamId)
        AND (@Year IS NULL OR YEAR(P.RequestCreatedOn) = @Year)
    ORDER BY 
        das.DASId ASC;
END
GO

CREATE PROCEDURE DD_SP_GetTerritoriesByTeamIds
    @TeamIds VARCHAR(MAX)
AS
BEGIN
    DECLARE @TeamIdTable TABLE (TeamId INT);

    INSERT INTO @TeamIdTable (TeamId)
    SELECT CAST(Value AS INT)
    FROM dbo.SplitString(@TeamIds, ',');
	    SELECT TerritoryId, TerritoryName
    FROM tblTerritoryMasterNew
    WHERE TeamId IN (SELECT TeamId FROM @TeamIdTable);
END
GO

CREATE PROCEDURE DD_SP_GETPENDINGPOR
AS
BEGIN

	SELECT 
		das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime,
		das.NoofMonths,p.ProjectId,br.Brick 
	FROM 
		DAS_DD_DASProject das
		INNER JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
		INNER JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
		INNER JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
		INNER JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 
		INNER JOIN  DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
		INNER JOIN  SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
		INNER JOIN  SS_Brick br ON ret.BrickID = br.BrickID 
	WHERE das.ProjectStatusId = 3  AND das.NoofMonths = 1 AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
END 
GO



CREATE PROCEDURE DD_SP_GETPENDINGMULTIPOR
AS
BEGIN
    
	SELECT 
        das.DASId, das.TeamId, 
        tm.Name as TeamName, 
        das.TerritoryId, ter.TerritoryName,        das.SPO_Name, 
        das.CustomerName,         das.CustomerCity,         br.Brick,         das.Honorarium, 
        trans.DataEntryDateTime,         das.NoofMonths,         p.ProjectId
    FROM 
        DAS_DD_DASProject das
    INNER JOIN   DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
    INNER JOIN   SS_TEAM tm ON das.TeamId = tm.TeamId
    INNER JOIN   tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
    INNER JOIN   DAS_DD_Project p ON das.ProjectId = p.ProjectId 
    INNER JOIN   DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
    INNER JOIN   SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
    INNER JOIN   SS_Brick br ON ret.BrickID = br.BrickID 
    WHERE 
        das.ProjectStatusId = 3 
        AND das.NoofMonths > 1 		
		AND das.NoofMonths > ( SELECT count(*) UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId AND UploadConsent IS NOT NULL)


END
GO


Create Procedure DD_SP_UpdateUnderperformingComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@UserRole VARCHAR(50),
@Id INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			UPDATE DAS_DD_InsertUnderperformingComment
			SET Comment = @Comment , AddedOn = GETDATE(),AddedBy = @AddedBy , UserRole = @UserRole 
			WHERE Id  = @Id

			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


Create Procedure DD_SP_InsertReplyComment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@Id INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			INSERT INTO DAS_DD_InsertReplyComment(Comment, AddedOn, AddedBy, CommentID) VALUES (@Comment, GETDATE() , @AddedBy, @Id)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO

--Added by : Muhammad Shoaib on 23 May 2024
 
CREATE PROCEDURE DD_SP_GetSinglePORGreaterLessThan
@Amount DECIMAL ,
@ntype INT
AS
BEGIN
	 	IF(@ntype =1)
		SELECT 
			das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime,
			das.NoofMonths,p.ProjectId,br.Brick 
		FROM 
			DAS_DD_DASProject das
			INNER JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
			INNER JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
			INNER JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			INNER JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 
			INNER JOIN  DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
			INNER JOIN  SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
			INNER JOIN  SS_Brick br ON ret.BrickID = br.BrickID 
		WHERE das.ProjectStatusId = 3  AND das.NoofMonths = 1 AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
		AND das.Honorarium > @Amount 

	ELSE IF(@ntype =2)
		SELECT 
			das.DASId, das.TeamId, tm.Name as TeamName, das.TerritoryId, ter.TerritoryName ,das.SPO_Name, das.CustomerName,das.CustomerCity,das.Honorarium, trans.DataEntryDateTime,
			das.NoofMonths,p.ProjectId,br.Brick 
		FROM 
			DAS_DD_DASProject das
			INNER JOIN  DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
			INNER JOIN  SS_TEAM tm ON das.TeamId = tm.TeamId
			INNER JOIN  tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			INNER JOIN  DAS_DD_Project p ON das.ProjectId = p.ProjectId 
			INNER JOIN  DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
			INNER JOIN  SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
			INNER JOIN  SS_Brick br ON ret.BrickID = br.BrickID 
		WHERE das.ProjectStatusId = 3  AND das.NoofMonths = 1 AND Not Exists (Select DAS_ID from DAS_DD_InsertProofOfReceipt Where DAS_ID = Das.DASId)
		AND das.Honorarium < @Amount 
END
GO



CREATE PROCEDURE DD_SP_GetMultiplePORGreaterLessThan
@Amount DECIMAL ,
@ntype INT
AS
BEGIN
	IF(@ntype = 1)
		SELECT 
			das.DASId, das.TeamId, 
			tm.Name as TeamName, 
			das.TerritoryId, ter.TerritoryName,        das.SPO_Name, 
			das.CustomerName,         das.CustomerCity,         br.Brick,         das.Honorarium, 
			trans.DataEntryDateTime,         das.NoofMonths,         p.ProjectId
		FROM 
			DAS_DD_DASProject das
		INNER JOIN   DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
		INNER JOIN   SS_TEAM tm ON das.TeamId = tm.TeamId
		INNER JOIN   tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
		INNER JOIN   DAS_DD_Project p ON das.ProjectId = p.ProjectId 
		INNER JOIN   DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
		INNER JOIN   SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
		INNER JOIN   SS_Brick br ON ret.BrickID = br.BrickID 
		WHERE 
			das.ProjectStatusId = 3 
			AND das.NoofMonths > 1 		
			AND das.NoofMonths > ( SELECT count(*) UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId AND UploadConsent IS NOT NULL)
			AND das.Honorarium > @Amount
	ELSE IF(@ntype =2)
		SELECT 
				das.DASId, das.TeamId, 
				tm.Name as TeamName, 
				das.TerritoryId, ter.TerritoryName,        das.SPO_Name, 
				das.CustomerName,         das.CustomerCity,         br.Brick,         das.Honorarium, 
				trans.DataEntryDateTime,         das.NoofMonths,         p.ProjectId
			FROM 
				DAS_DD_DASProject das
			INNER JOIN   DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code 
			INNER JOIN   SS_TEAM tm ON das.TeamId = tm.TeamId
			INNER JOIN   tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			INNER JOIN   DAS_DD_Project p ON das.ProjectId = p.ProjectId 
			INNER JOIN   DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
			INNER JOIN   SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
			INNER JOIN   SS_Brick br ON ret.BrickID = br.BrickID 
			WHERE 
				das.ProjectStatusId = 3 
				AND das.NoofMonths > 1 		
				AND das.NoofMonths > ( SELECT count(*) UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId AND UploadConsent IS NOT NULL)
				AND das.Honorarium < @Amount
END
GO

--Added by : Muhammad Shoaib on 24 May 2024

CREATE Procedure DD_SP_CreateDASForWeb_EntryLogs	
@DasId INT,
@EmpId INT, 
@StatusId INT,
@EmpRole VARCHAR(50)

AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			INSERT DAS_DD_TransactionLogTAB (Code , EmpId , DataEntryDateTime , EmpRole , Status , FormId) Values(@DasId , @EmpId , GETDATE() , @EmpRole, @StatusId , 2)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO



--added by : Safra On 24 May 2024
CREATE PROCEDURE DD_SP_GetProductDataForLastSixMonths
   @DASID INT
AS
BEGIN
    DECLARE @GivenDate DATE;
    DECLARE @ProjectID INT;
    DECLARE @ProductIDs NVARCHAR(MAX) = '';

    -- Get CreatedOn date and ProjectId from DAS_DD_DASProject table
    SELECT TOP 1 @GivenDate = dp.CreatedOn,
                 @ProjectID = dp.ProjectId
    FROM DAS_DD_DASProject dp
    WHERE dp.DASID = @DASID
    ORDER BY dp.CreatedOn DESC;

    -- Get ProductId from DAS_DD_ProjProduct table
    SELECT @ProductIDs = @ProductIDs + ProductId + ','
    FROM DAS_DD_ProjProduct dpp
    WHERE dpp.ProjectId = @ProjectID;

    -- Remove the trailing comma
    SET @ProductIDs = LEFT(@ProductIDs, LEN(@ProductIDs) - 1);

    -- Calculate the first date of the month six months ago
    DECLARE @StartDate DATE = DATEADD(MONTH, -6, DATEFROMPARTS(YEAR(@GivenDate), MONTH(@GivenDate), 1));
    -- Calculate the last date of the previous month
    DECLARE @EndDate DATE = EOMONTH(DATEADD(MONTH, -1, @GivenDate));

    -- Split the comma-separated list using a recursive CTE
     ;WITH SplitProductIDs AS (
    SELECT 
        CAST(NULLIF(LEFT(@ProductIDs, CHARINDEX(',', @ProductIDs + ',') - 1), '') AS NVARCHAR) AS ProductID,
        STUFF(@ProductIDs, 1, CHARINDEX(',', @ProductIDs + ','), '') AS RemainingProductIDs
    WHERE
        @ProductIDs IS NOT NULL AND @ProductIDs <> ''
    UNION ALL
    SELECT 
        CAST(NULLIF(LEFT(RemainingProductIDs, CHARINDEX(',', RemainingProductIDs + ',') - 1), '') AS NVARCHAR),
        STUFF(RemainingProductIDs, 1, CHARINDEX(',', RemainingProductIDs + ','), '')
    FROM 
        SplitProductIDs
    WHERE 
        RemainingProductIDs <> ''
	)
    SELECT 
        [ProductID],
        [FiscalYearFromDate],
        [FiscalYearToDate],
        [JanTP],
        [FebTP],
        [MarTP],
        [AprTP],
        [MayTP],
        [JunTP],
        [JulTP],
        [AugTP],
        [SepTP],
        [OctTP],
        [NovTP],
        [DecTP]
    FROM 
        [PharmaCRM].[dbo].[SS_Product_Setup]
    WHERE 
        FiscalYearFromDate <= @EndDate 
        AND FiscalYearToDate >= @StartDate
        AND ProductID IN (SELECT ProductID FROM SplitProductIDs);
END;
GO

CREATE PROCEDURE DD_SP_GetLastSixMonthsForDAS
    @DAS_Id INT
AS
BEGIN
    DECLARE @GivenDate DATE;

    -- Get the CreatedOn date for the specified DAS Id
    SELECT @GivenDate = CreatedOn
    FROM DAS_DD_DASProject
    WHERE DASId = @DAS_Id;

    WITH LastSixMonthsCTE AS (
      SELECT DATEADD(MONTH, -1, @GivenDate) AS MonthStart, @GivenDate AS MonthEnd
      UNION ALL
      SELECT DATEADD(MONTH, -1, MonthStart), MonthStart
      FROM LastSixMonthsCTE
      WHERE DATEDIFF(MONTH, MonthStart, @GivenDate) < 6
    )
    SELECT 
        FORMAT(MonthStart, 'MMMM') AS MonthName,
        YEAR(MonthStart) AS Year
    FROM LastSixMonthsCTE
    ORDER BY MonthStart DESC;
END;
GO



CREATE PROCEDURE [dbo].[DD_SP_GetProofOfReceiptData]
@ProofType INT 
AS
BEGIN
    -- Add debugging message
    PRINT 'ProofType: ' + CAST(@ProofType AS VARCHAR(10));

    IF @ProofType = 1
    BEGIN
        PRINT 'Executing ProofType 1 Query';
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium, trans.DataEntryDateTime, por.uploadedOn, por.UploadConsent AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused IS NULL 
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId 
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code AND trans.FormId = 5
        WHERE 
            das.ProjectStatusId = 3;
    END
    ELSE
    BEGIN
        PRINT 'Executing ProofType 2 Query';
        SELECT 
            das.DASId, das.TeamId, tm.Name AS TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, br.Brick, das.Honorarium,
			trans.DataEntryDateTime, por.uploadedOn, por.Refusal AS Proof
        FROM 
            DAS_DD_DASProject das
        INNER JOIN 
            DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 1
        INNER JOIN 
            SS_TEAM tm ON das.TeamId = tm.TeamId 
        INNER JOIN 
            tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
        INNER JOIN 
            DAS_DD_Project p ON das.ProjectId = p.ProjectId
        INNER JOIN 
            DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
        INNER JOIN 
            SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
        INNER JOIN 
            SS_Brick br ON ret.BrickID = br.BrickID 
        INNER JOIN 
            DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code AND trans.FormId = 5
        WHERE
            das.ProjectStatusId = 3 

    END
END
GO;






--added by : Safra On 30 May 2024
CREATE PROCEDURE DD_SP_GetPORByDASID
	@DASID INT
AS
BEGIN
	Select C.Id, P.DASId,  C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,C.Refusal, C.UploadConsent

FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.DAS_ID = @DASID
END
GO


CREATE PROCEDURE DAS_DD_GetDASChemistList
AS
BEGIN
    -- Define the CTE for Brick data
    WITH BrickData AS (
        SELECT 
            PM.ProjectId,
            B.BrickID,
            B.Brick
        FROM DAS_DD_ProjMedical AS PM
        LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
        LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID
    ),
    ProjectDetails AS (
        SELECT 
            P.DASId,  
           (Select Name from vEmployeeAll Where EmpId =  DP.CreatedBy) as CreatedBy,
            DP.RequestCreatedOn, 
            E.Active, 
            DP.UserRole, 
            (SELECT Name FROM SS_Team WHERE TeamId = COALESCE(P.TeamId, DP.TeamId))  AS EffectiveTeamId,
            DP.CustomerName,
            DP.CustomerCity,
            P.ProjectId,
            P.AcademicSpeciality,
            P.Honorarium,
            DP.ProjectDuration,
            DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE()) AS DurationPassed,
            DP.TrackingRequest,
            P.ClosingReason,
            P.TerritoryId,
            DP.CustomerCode,
            (SELECT Name FROM SS_Team WHERE TeamId = COALESCE(P.TeamId, DP.TeamId)) AS Team,
            (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) AS Salestarget,
            (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) AS Territory,
            (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn,
            (Select Name from vEmployeeAll Where EmpId =(  SELECT TOP 1 AddedBy FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC)) AS AddedBy,
			( SELECT TOP 1 AddedOn FROM DAS_DD_ProjMedicalHistory WHERE ProjectId = P.ProjectId ORDER BY AddedOn DESC) AS AddedOn
        FROM DAS_DD_DASProject AS P 
        LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId 
        LEFT JOIN vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
    )
    
    -- Main query
    SELECT 
        PD.DASId,  
        PD.CreatedBy,
        PD.RequestCreatedOn, 
        PD.Active, 
        PD.UserRole, 
        PD.Team,
        PD.CustomerName,
        PD.CustomerCity,
        STUFF((
            SELECT ', ' + B.Brick
            FROM BrickData AS B
            WHERE B.ProjectId = PD.ProjectId
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
        PD.AcademicSpeciality,
        PD.Honorarium,
        PD.Salestarget,
        PD.ProjectDuration,
        PD.DurationPassed,
        PD.TrackingRequest,
        PD.ClosingReason,
        PD.Territory,
        PD.CustomerCode,
        PD.ApprovedOn,
        PD.AddedBy,
		PD.AddedOn
    FROM ProjectDetails AS PD
    WHERE PD.ProjectDuration > PD.DurationPassed
    GROUP BY 
        PD.DASId,  
        PD.ProjectId,
        PD.CreatedBy,
        PD.RequestCreatedOn, 
        PD.Active, 
        PD.UserRole, 
        PD.Team,
        PD.CustomerName,
        PD.CustomerCity, 
        PD.EffectiveTeamId,
        PD.AcademicSpeciality,
        PD.Honorarium, 
        PD.ProjectDuration,
        PD.DurationPassed,
        PD.TrackingRequest,
        PD.ClosingReason, 
        PD.TerritoryId,
        PD.CustomerCode,
        PD.ApprovedOn,
		PD.Salestarget,
		PD.Territory,
        PD.AddedBy, PD.AddedOn;
END;
GO

CREATE PROCEDURE DD_SP_GetPORByDASIDMultiple
	@DASID INT
AS
BEGIN
	Select C.Id, P.DASId,  C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,C.Refusal, C.UploadConsent

FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_InsertProofOfReceipt C ON P.DASId = C.DAS_ID
Where C.DAS_ID = @DASID AND (C.IsAckowledge != 1  OR C.IsAckowledge IS NULL)
END
GO


CREATE PROCEDURE DAS_SP_UpdateAcknowledgementProofOfReceiptPolicyMultiple 
    @AcknowledgedOn datetime,
    @AcknowledgedBy NVARCHAR(50),   
	@IsAckowledge bit,
    @DASId INT,
    @Id INT
AS
BEGIN
UPDATE DAS_DD_InsertProofOfReceipt 
    SET AcknowledgedOn = @AcknowledgedOn,
        AcknowledgedBy = @AcknowledgedBy,
		IsAckowledge = @IsAckowledge
		
    WHERE Id = @Id AND  DAS_ID = @DASId;
END
GO


CREATE TABLE DAS_DD_ProjMedicalHistory (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    ProjMedId INT NULL,
    ProjectId INT NULL,
    MedicalStore NVARCHAR(255) NULL,
    SalesShare DECIMAL(18,2) NULL,
    City NVARCHAR(255) NULL,
    Brick NVARCHAR(255) NULL,
    AddedOn DATETIME NULL,
    AddedBy NVARCHAR(255) NULL
);
Go;

CREATE PROCEDURE [dbo].[DAS_DD_CreateProjChemistHistory]
    @ProjectId INT,
    @MedicalStoreId VARCHAR(8),
    @SalesShare DECIMAL(5, 2),
    @CityId VARCHAR(100) = NULL,
    @Brick VARCHAR(100) = NULL,
    @AddedBy NVARCHAR(255)
AS
BEGIN
  SET NOCOUNT ON;
 DECLARE @NewProjMedIdTable TABLE (DAS_DD_ProjMedicalId INT);

    -- Insert into DAS_DD_ProjMedical and capture the new ID
    INSERT INTO DAS_DD_ProjMedical (ProjectId, MedicalStoreId, SalesShare, CityId, Brick)
    OUTPUT INSERTED.DAS_DD_ProjMedicalId INTO @NewProjMedIdTable
    VALUES (@ProjectId, @MedicalStoreId, @SalesShare, @CityId, @Brick);

	  -- Retrieve the new ID from the table variable
    DECLARE @NewProjMedId INT;
    SELECT @NewProjMedId = DAS_DD_ProjMedicalId FROM @NewProjMedIdTable;

    -- Insert into DAS_DD_ProjMedicalHistory using the captured ID
    INSERT INTO DAS_DD_ProjMedicalHistory (ProjMedId, ProjectId, MedicalStore, SalesShare, City, Brick, AddedOn, AddedBy)
    VALUES (
        @NewProjMedId,
        @ProjectId,
        @MedicalStoreId,
        @SalesShare,
        @CityId,
        @Brick,
        GETDATE(),  -- Assuming current date and time for AddedOn
        @AddedBy  -- Using the input parameter for AddedBy
    );
END;
GO


CREATE PROCEDURE DAS_DD_UpdateProjChemistHistory
    @Id INT,
    @ProjMedId INT,
    @ProjectId INT,
    @MedicalStore NVARCHAR(255),
    @SalesShare DECIMAL(18,2),
    @City NVARCHAR(255),
    @Brick NVARCHAR(255),
    @AddedOn DATETIME,
    @AddedBy NVARCHAR(255)
AS
BEGIN
    UPDATE DAS_DD_ProjChemistHistory
    SET ProjMedId = @ProjMedId,
        ProjectId = @ProjectId,
        MedicalStore = @MedicalStore,
        SalesShare = @SalesShare,
        City = @City,
        Brick = @Brick,
        AddedOn = @AddedOn,
        AddedBy = @AddedBy
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE DAS_DD_DeleteProjChemistHistory
    @Id INT
AS
BEGIN
    DELETE FROM DAS_DD_ProjChemistHistory
    WHERE Id = @Id;
END;
GO

CREATE PROCEDURE DAS_DD_GetDASChemistListByDASId
    @DasId INT
AS
BEGIN
Select PM.DAS_DD_ProjMedicalId as Id, PM.ProjectId,SR.Retailer as Chemist,SR.RetailerID as RetailerID, C.City, C.CityID, PM.SalesShare, BR.BrickID, BR.Brick
from DAS_DD_DASProject as DP
INNER JOIN DAS_DD_ProjMedical as PM ON DP.ProjectId = PM.ProjectId
INNER JOIN SS_Retailer as SR ON SR.RetailerID = PM.MedicalStoreId
INNER JOIN SS_Brick as BR ON BR.BrickID = SR.BrickID 
INNER JOIN SS_City as C ON C.CityID = BR.CityID
Where DP.DasId = @DasId;
END
GO

CREATE PROCEDURE DD_SP_GetCityLookup
AS
BEGIN
	select CityID, City from SS_City
END
GO


CREATE PROCEDURE DD_SP_GetRetailersByCityId
    @CityId INT
AS
BEGIN
      SELECT 
        a.RetailerID,
        R.Retailer,
        b.CityID,
		R.BrickID,
		BR.Brick

    FROM 
        SS_Retailer_Mapping_Distributor AS a
    INNER JOIN 
        SS_Distributor AS b ON a.DistributorID = b.DistributorID
    INNER JOIN 
        SS_Retailer AS R ON a.RetailerID = R.RetailerID
	 INNER JOIN 
        SS_City AS C ON C.CityID = b.CityID
	 INNER JOIN 
        SS_Brick  AS BR ON BR.BrickID = R.BrickID
    WHERE 
        b.CityID = @CityId;
END;
GO

CREATE PROCEDURE DD_SP_GETMedicalStoresAgainstTerritories
	@TerritoryId INT
AS
BEGIN
	Select PM.MedicalStoreId, R.Retailer, PM.SalesShare, PM.Brick, PM.CityId, C.City from  DAS_DD_Project as P 
INNER JOIN DAS_DD_ProjMedical as PM ON P.ProjectId = PM.ProjectId 
INNER JOIN SS_Retailer AS R ON PM.MedicalStoreId = R.RetailerID
INNER JOIN SS_City AS C ON C.CityID = PM.CityId
Where P.TerritoryId = @TerritoryId
Group by  R.Retailer, PM.MedicalStoreId, PM.SalesShare,PM.Brick, PM.CityId, C.City
END
GO


CREATE PROCEDURE DD_SP_UpdateProjMedicalAndHistory
    @ProjMedId INT,
    @ProjectId INT,
    @City NVARCHAR(255),
    @Chemists NVARCHAR(255),
    @SalesShare DECIMAL(18, 2),
    @Brick NVARCHAR(255),
    @AddedBy NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    -- Update DAS_DD_ProjMedical
    UPDATE DAS_DD_ProjMedical
    SET
        CityId = @City,
        MedicalStoreId = @Chemists,
        SalesShare = @SalesShare,
        Brick = @Brick
    WHERE
        DAS_DD_ProjMedicalId = @ProjMedId
        AND ProjectId = @ProjectId;

    -- Update DAS_DD_ProjMedicalHistory
    UPDATE DAS_DD_ProjMedicalHistory
    SET
        City = @City,
        MedicalStore = @Chemists,
        SalesShare = @SalesShare,
        Brick = @Brick,
        AddedBy = @AddedBy
    WHERE
        ProjMedId = @ProjMedId
        AND ProjectId = @ProjectId;
END
GO


CREATE PROCEDURE DAS_DD_DeleteProjMedicalAndHistory
    @ProjMedId INT,
    @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Delete from DAS_DD_ProjMedical
    DELETE FROM DAS_DD_ProjMedical
    WHERE
        DAS_DD_ProjMedicalId = @ProjMedId
        AND ProjectId = @ProjectId;

    -- Delete from DAS_DD_ProjMedicalHistory
    DELETE FROM DAS_DD_ProjMedicalHistory
    WHERE
        ProjMedId = @ProjMedId
        AND ProjectId = @ProjectId;
END
GO


Create Procedure DD_SP_InsertUnderperformingCommentWithAttachment
@Comment VARCHAR(50), 
@AddedBy VARCHAR(50), 
@UserRole VARCHAR(50),
@ProjectId INT,
@attachment VARCHAR(MAX)
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			
			
			INSERT INTO DAS_DD_InsertUnderperformingComment(Comment, AddedOn, AddedBy, ProjectId, UserRole, Attachment) VALUES (@Comment, GETDATE() , @AddedBy,@ProjectId, @UserRole, @attachment)
			
			COMMIT TRANSACTION
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO


--added by : Muhammad Shoaib On 03 June 2024


Create Procedure [dbo].[DD_SP_SaveFcmTokenAndUserDetails]
@userId NVARCHAR(50),
@FcmToken NVARCHAR(MAX), 
@Udid NVARCHAR(MAX), 
@EmpId INT,
@Token NVARCHAR(MAX),
@DeviceType INT
AS
BEGIN
	BEGIN TRANSACTION
		BEGIN TRY			

			INSERT INTO DAS_DD_SaveFCMToken(UserId, FCM_Token, UDID, EmpId, Token, LoginTime, DeviceType) 
			VALUES(@userId, @FcmToken, @Udid, @EmpId, @Token, GETDATE(), @DeviceType)

			COMMIT TRANSACTION;
		END TRY
	BEGIN CATCH
		PRINT 'Error occurred: ' + ERROR_MESSAGE();
		ROLLBACK TRANSACTION
	END CATCH
END
GO



--added by : Muhammad Shoaib On 04 June 2024
CREATE PROCEDURE [dbo].[DD_SP_DeleteFcmToken]
@UDID VARCHAR(MAX)
AS
BEGIN
   BEGIN TRANSACTION;
	BEGIN TRY
        IF EXISTS (SELECT * FROM DAS_DD_SaveFCMToken WHERE UDID = @UDID)
        BEGIN
            DELETE FROM DAS_DD_SaveFCMToken WHERE UDID = @UDID;
            COMMIT TRANSACTION;
        END
	COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        --PRINT 'Error occurred: ' + ERROR_MESSAGE();
        ROLLBACK TRANSACTION;
    END CATCH;
END;
GO


CREATE PROCEDURE DD_SP_GetProjectsById
	@projectId INT
AS
BEGIN 
	SELECT P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID,  cp.ProductId as CP_ID ,
	cp.ProductName as CP_NAME, cp.Units as Units, tr.TerritoryName,
	p.SPO_Name, p.RequestCreatedOn, p.CustomerName,	p.CustomerSpeciality, p.CustomerCity, 
	SS_Product_Setup.Product, pr.Units, pr.Value, st.Name

	FROM DAS_DD_Project AS P

	LEFT JOIN DAS_DD_ProjProduct Pr ON  P.ProjectId = pr.ProjectId
	LEFT JOIN DAS_DD_ProjTeams Prt ON  p.ProjectId = Prt.FK_DAS_DD_ProjectId
	LEFT JOIN DAS_DD_CompetitorProduct cp ON  cp.ProductId = pr.ProductId And cp.projectId  = pr.ProjectId
	LEFT JOIN tblTerritoryMasterNew tr ON p.TerritoryId = tr.TerritoryId	
	LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
	LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
	LEFT JOIN SS_Team  St ON t.FK_TeamId= st.TeamId

	WHERE P.ProjectId = @projectId 	
	And SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId)
	And SS_Product_Setup.ProductID = Pr.ProductId
	
END
GO

CREATE PROCEDURE DD_SP_GetFcmToken
@Designation VARCHAR(50)
AS
BEGIN
	select emp.Name , tk.UserId , tk.FCM_Token ,tk.UDID, emp.EmpId from vEmployeeAll emp
	JOIN DAS_DD_SaveFCMToken tk ON emp.EmpId = tk.empid 
	WHERE Designation = @Designation
END
GO









CREATE PROCEDURE [dbo].[DD_SP_GETMULTIUNDERPERFORMING]
AS
BEGIN			
		WITH ProjectDetails AS (
			SELECT 
				p.ProjectId, p.TeamId, t.Name as TeamName, p.TerritoryId, ter.TerritoryName, p.SPO_Name, p.CustomerCode, p.CustomerName,
				p.CustomerSpeciality, p.CustomerCity, pro.ProductId, pro.Units, pro.Value,das.Honorarium, das.AcademicSpeciality, cm.Id, cm.Comment, cm.AddedBy, emp1.Name, 
				cm.AddedOn, cm.Attachment,rcm.Id as ReplyCommentId, rcm.Comment as ReplyComment, rcm.AddedBy as ReplyCommentEmpId, rcm.AddedOn as ReplyAddedOn, 
				emp2.Name as ReplyAddedByName, ROW_NUMBER() OVER (PARTITION BY p.ProjectId ORDER BY p.ProjectId) AS rn
				FROM 
					DAS_DD_Project p
				LEFT JOIN DAS_DD_ProjProduct pro ON p.ProjectId = pro.ProjectId
				LEFT JOIN DAS_DD_DASProject das ON p.ProjectId = das.ProjectId
				LEFT JOIN SS_TEAM t ON p.TeamId = t.TeamId
				LEFT JOIN tblTerritoryMasterNew ter ON p.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pro.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
				LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
				LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
				WHERE 
					p.ProjectId IN (
						SELECT pt.FK_DAS_DD_ProjectId
						FROM DAS_DD_ProjTeams pt
						INNER JOIN DAS_DD_Project p ON p.ProjectId = pt.FK_DAS_DD_ProjectId
						WHERE p.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
						GROUP BY pt.FK_DAS_DD_ProjectId
						HAVING COUNT(pt.Fk_TeamId) > 1
					)
			)
			SELECT 
				ProjectId, TeamId, TeamName, TerritoryId, TerritoryName, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, CustomerCity,ProductId, Units, Value,
				Honorarium, AcademicSpeciality, Id, Comment, AddedBy, Name, AddedOn, Attachment, ReplyCommentId, ReplyComment, ReplyCommentEmpId, ReplyAddedOn, ReplyAddedByName
			FROM ProjectDetails			
			ORDER BY ProjectId;
END
GO




