--Tables QUERY 
--added by : Muhammad Shoaib on 15 March 2024

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_ProjMedicalHistory')
BEGIN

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
END
GO

--added by : Muhammad Shoaib on 18 March 2024 

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_ProjectStatus')
BEGIN
CREATE TABLE DAS_DD_ProjectStatus(
Id int primary key identity(1,1),
[Status] varchar(20)
)
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_Project')
BEGIN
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
	CreatedBy INT,
    UserRole VARCHAR(50),	
    TeamId INT,
	TeamName VARCHAR(50),
	RequestCreatedOn DATETIME,
	ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id),
	CreatedOn DATETIME
);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_ProjMedical')
BEGIN
    CREATE TABLE DAS_DD_ProjMedical (
        DAS_DD_ProjMedicalId INT PRIMARY KEY IDENTITY(1,1),
        ProjectId INT FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),     
        MedicalStoreId VARCHAR(8),
        SalesShare DECIMAL(18, 2),
        CityId VARCHAR(8) NULL,
        Brick VARCHAR(100) NULL
    );
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_ProjProduct')
BEGIN
	CREATE TABLE DAS_DD_ProjProduct (
    DAS_DD_ProjProduct INT PRIMARY KEY IDENTITY(1,1),   
	ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId), 	
	ProductId VARCHAR(10) ,
	Units Decimal(18,2) NULL ,
	Value Decimal(18,2) NULL ,
	SalesLastSixMonthsValue Decimal(18,2) NULL
);
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_ProjTeams')
BEGIN
	CREATE TABLE DAS_DD_ProjTeams (
    DAS_DD_ProjTeams INT PRIMARY KEY IDENTITY(1,1),   
	FK_TeamId INT foreign key references  SS_Team(TeamId),   
	FK_DAS_DD_ProjectId int FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),  		
	EmployeeId int 
);
END


-- added by : S.M.Owais on 21 March 2024

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_DASProject')
BEGIN
CREATE TABLE DAS_DD_DASProject (
    DASId INT PRIMARY KEY IDENTITY(1,1),
    TerritoryId VARCHAR(50),
    SPO_Name VARCHAR(50),
    CustomerName VARCHAR(50),
    CustomerCode VARCHAR(50),
    CustomerSpeciality VARCHAR(50),
    CustomerCity VARCHAR(50),
    AcademicSpeciality VARCHAR(MAX),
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
    ClosedBy INT NULL,
	UserRole VARCHAR(50) NULL,
	DsDuration VARCHAR(50) NULL,
	DASCode VARCHAR(100),
	UpdatedOn DATETIME NULL,
	UpdatedBy VARCHAR(50) NULL
);
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_DASVendorQuotation')
BEGIN
CREATE TABLE DAS_DD_DASVendorQuotation(
    Id int primary key identity(1,1),
    [Vendorname] varchar(20),
    [Amount] decimal(18,2),
    [FilePath] NVARCHAR(max),
    [IsRecommended] bit,
    DASId INT FOREIGN KEY REFERENCES DAS_DD_DASProject(DASId),
	LastSavedBy varchar(50) , 
	LastSavedOn datetime 
);

END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_AcademicService')
BEGIN
CREATE TABLE DAS_DD_AcademicService(
    Id INT PRIMARY KEY IDENTITY,
    [Description] VARCHAR(MAX),
    [ApprovedBy] INT,
    [ApprovedOn] DATETIME,
    Code VARCHAR(10)
);
END
GO


-- added by : Muhammad Shoaib on 15 April 2024

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_InsertConsentPolicy')
BEGIN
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
END
GO

-- added by : Muhammad Shoaib on 16 April 2024
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_TeamBudgetSummary')
BEGIN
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
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_CompetitorProduct')
BEGIN
	CREATE TABLE DAS_DD_CompetitorProduct (
		Id INT PRIMARY KEY IDENTITY(1, 1),
		ProductId VARCHAR(50),
		ProductName VARCHAR(255),
		Units DECIMAL(18, 2),
		projectId int foreign key references DAS_DD_Project(ProjectId))
	
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_FormData')
BEGIN
	CREATE TABLE DAS_DD_FormData
	(
	Id int primary key identity(1,1),
	FormName varchar(50)
	)
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_TransactionLogTAB')
BEGIN
	CREATE TABLE DAS_DD_TransactionLogTAB (
		ID int IDENTITY(1,1) PRIMARY KEY,
		Code nVarchar(255),
		EmpId int NOT NULL,
		DataEntryDateTime DATETIME,
		EmpRole nVarchar(255),
		Status int,
		FormId int foreign key references DAS_DD_FormData(Id)
);
END
GO


--added by Areeb Shahid 03-May-2024


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_PoliciesMasterTAB')
BEGIN
CREATE TABLE DAS_DD_PoliciesMasterTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	Name nVarchar(500),
);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_PoliciesDetailTAB')
BEGIN
CREATE TABLE DAS_DD_PoliciesDetailTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	PolicyId int FOREIGN KEY REFERENCES DAS_DD_PoliciesMasterTAB(ID), 
	Settings nVarchar(Max) , 
	DataEntryEditUserId Varchar(255) , 
	DataEntryEditDateTime DateTime
);
END
GO

--added by Muhammad Shoaib On 08-May-2024

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_BankData')
BEGIN
	CREATE TABLE DAS_DD_BankData(			
	Id int primary key identity(1,1),
	BankName varchar(50)
	)
END

GO



IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_PaymentMode')
BEGIN

	CREATE TABLE DAS_DD_PaymentMode
	(
	Id int primary key identity(1,1),
	Mode varchar(50)
	)
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_AnnualBudget_Teams')
BEGIN

CREATE TABLE DAS_DD_AnnualBudget_Teams(
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FiscalYear] [nvarchar](50) NOT NULL,
	[TeamId] [nvarchar](50) NOT NULL,
	[TeamName] [nvarchar](100) NOT NULL,
	[BudgetRps] [int] NOT NULL,
	[CanBudgetExceed] [bit] DEFAULT(0) NOT NULL,
	[LastSavedBy] [nvarchar](100) NOT NULL,
	[LastSavedOn] [datetime2](7) NOT NULL
) 
END
GO

-- added by:  Muhammad Shoaib on 15 May 24 ---

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_InsertProofOfReceipt')
BEGIN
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
END
GO


-- added by:  Muhammad Shoaib on 21 May 24 ---

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_InsertUnderperformingComment')
CREATE TABLE DAS_DD_InsertUnderperformingComment
(
	Id INT PRIMARY KEY IDENTITY(1, 1),
	Comment NVARCHAR(MAX) NULL,
	AddedOn DATETIME NULL,
	AddedBy VARCHAR(50) NULL,
	ProjectId INT FOREIGN KEY REFERENCES DAS_DD_Project(ProjectId),
	Attachment VARCHAR(MAX) NULL,
	UserRole VARCHAR(50) NULL
)
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_InsertReplyComment')
BEGIN
CREATE TABLE DAS_DD_InsertReplyComment
(	
	Id INT PRIMARY KEY IDENTITY(1, 1),
	Comment NVARCHAR(MAX) NULL,
	AddedOn DATETIME NULL,
	AddedBy VARCHAR(50) NULL,
	CommentID INT FOREIGN KEY REFERENCES DAS_DD_InsertUnderperformingComment(Id)
)
END
GO

--added by : Muhammad Shoaib on 03 June 2024
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_SaveFCMToken')
BEGIN
	CREATE TABLE DAS_DD_SaveFCMToken
	(
	Id INT PRIMARY KEY IDENTITY(1,1),
	UserId VARCHAR(50) NULL,
	FCM_Token VARCHAR(MAX) NULL,
	UDID VARCHAR(MAX) NULL,
	EmpId INT NULL,
	Token VARCHAR(MAX) NULL,
	LoginTime DATETIME NULL,
	DeviceType INT NULL
	)

END
	GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_DASVerificationTable')
BEGIN

	CREATE TABLE DAS_DD_DASVerificationTable
	(
		DAS_ID INT,
		VerificationDoneby NVARCHAR(255) NULL,
		VerificationDoneon DATETIME NULL,
		VerficationOutcome NVARCHAR(255) NULL,
		VerfierRemark NVARCHAR(MAX) NULL,
		NotToBeVerified BIT DEFAULT 0
	);
END
GO

--added  by : Muhammad Shoaib on 06 June 2024
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DD_PushNotificationContent')
BEGIN
CREATE TABLE DAS_DD_PushNotificationContent
(
	Id INT PRIMARY KEY IDENTITY,
	NotificationLabel INT NULL,
	NotificationSubject VARCHAR(50),
	NotificationContent VARCHAR(MAX)
)
END
GO


--added  by : Muhammad Areeb on 06 Sept 2024
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_DDSecurityLogs')
BEGIN
	CREATE TABLE DAS_DDSecurityLogs(
		Id int PRIMARY KEY IDENTITY(1,1),
		LoginDateTime datetime Not null,
		LogoutdateTime datetime Null,
		IsLogin varchar(50) Not Null,
		LoginUserId varchar(50) Not Null,
		AppId varchar(50) Not Null,
		UdId nvarchar(Max) Not Null Default ''

	)
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DAS_DD_DASProject' AND COLUMN_NAME = 'IsRequestChangeTitleAcc')
ALTER TABLE DAS_DD_DASProject
ADD IsRequestChangeTitleAcc bit default 0
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DAS_DD_DASProject' AND COLUMN_NAME = 'RequestChangeTitleAcc')
ALTER TABLE DAS_DD_DASProject
ADD RequestChangeTitleAcc nvarchar(max) default NULL
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DAS_DD_Project' AND COLUMN_NAME = 'ProjectName')
ALTER TABLE DAS_DD_Project
ADD ProjectName nvarchar(max) default NULL
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'DAS_RoleHierarchyManagement')
BEGIN

	CREATE TABLE DAS_RoleHierarchyManagement (
		Id INT PRIMARY KEY IDENTITY(1,1), 
		RoleName NVARCHAR(MAX) NULL,
		Description NVARCHAR(MAX) NULL,
		IsFieldForce BIT NULL,
		IsHeadOffice BIT NULL,
		Active BIT NULL
	);
END
GO

