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
    TrackingRequest VARCHAR(50),
    ProjectDuration INT,	    
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id)
);

--added by : Muhammad Shoaib on 18 March 2024 

CREATE TABLE DAS_DD_ProjectStatus(
Id int primary key identity(1,1),
[Status] varchar(20)
)
GO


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
    ProjectStatusId INT FOREIGN KEY REFERENCES DAS_DD_ProjectStatus(Id),
    CreatedBy VARCHAR(50) -- New column added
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
GO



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
GO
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
    @PlannedExecutionDate DATE,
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




-- added by : Muhammad Shoaib on 15 April 2024

CREATE TABLE DAS_DD_InsertConsentPolicy
(
    Id INT PRIMARY KEY IDENTITY(1, 1),
    UploadConsent NVARCHAR(MAX) NULL,
    Refusal NVARCHAR(MAX) NULL,
    Designation NVARCHAR(50) NULL,
    PersonName NVARCHAR(50) NULL,
    DAS_ID INT FOREIGN KEY REFERENCES DAS_DD_DASProject(DASId)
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
	@nsType int =0
AS 
BEGIN

	IF @nsType = 0
	BEGIN
		SELECT * FROM DAS_DD_DASProject 
		INNER JOIN
		DAS_DD_InsertConsentPolicy 
		ON
		DAS_DD_DASProject.DASId = DAS_DD_InsertConsentPolicy.DAS_ID AND DAS_DD_DASProject.ProjectStatusId = 3 AND DAS_DD_InsertConsentPolicy.Refusal IS NOT NULL
	END

	ELSE
	BEGIN

		SELECT * FROM DAS_DD_DASProject 
		INNER JOIN
		DAS_DD_InsertConsentPolicy 
		ON
		DAS_DD_DASProject.DASId = DAS_DD_InsertConsentPolicy.DAS_ID AND DAS_DD_DASProject.ProjectStatusId = 3 AND DAS_DD_InsertConsentPolicy.Refusal IS NULL
	END
END

GO

CREATE PROCEDURE DD_SP_GetRateAndUnits
	@productId varchar(10)
AS
    BEGIN	
	    SELECT Sum(Units) as Units , Sum(Rate) as Rate , Month(InvoiceDate) as [Month] , Year(InvoiceDate)  as [Year] From SS_Vw_Sales
	    WHERE 
	    InvoiceDate >= DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 6, 0) And InvoiceDate < DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)
	    AND
	    [3S ProductID] = @productId 
	    GROUP BY Month(InvoiceDate) , Year(InvoiceDate)
    END
GO


-- added by : Muhammad Areeb on 17 April 2024

CREATE PROCEDURE [dbo].[DD_SP_Update_AcademicService]
	@Id int = 0,
	@Description nvarchar(max) = ''
AS
	BEGIN
		Update DAS_DD_AcademicService
		Set Description = @Description
		Where Id = @Id

		Select * From DAS_DD_AcademicService
		Where Id = @Id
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
    @Address VARCHAR(200),
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @CreatedBy VARCHAR(50),
    @LastClosingMonth DATETIME = NULL,
    @TrackingRequest VARCHAR(50) = NULL,
    @RequestCreatedOn DATETIME,
    @TeamId INT,
    @TeamName VARCHAR(50),
    @ProjectId INT OUTPUT -- Added output parameter for ProjectId
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, [Address], ProjectDuration, ProjectStatusId, CreatedBy, LastClosingMonth, TrackingRequest, RequestCreatedOn, TeamId, TeamName)
    VALUES (@TerritoryId, @SPO_Name, @DoctorCode, @Name, @Speciality, @Address, @ProjectDuration, @ProjectStatusId, @CreatedBy, @LastClosingMonth, @TrackingRequest, @RequestCreatedOn, @TeamId, @TeamName);

    SET @ProjectId = SCOPE_IDENTITY(); -- Assign the newly inserted ProjectId to the output parameter
END;
GO

--added by : Muhammad Areeb on 24 April 2024
Create Procedure [dbo].[Get_DAS_SP_ForWEB]
@enDasFilter int = 0
AS
	BEGIN
		IF @enDasFilter = 1
		BEGIN
				WITH LatestProjects AS (
						SELECT 
							ddp.DasId, 
							ddp.ProjectId, 
							ddp.CreatedOn,
							prj.ProjectStatusId AS ApprovalStatus,
							pp.ProductId,
							prj.UserRole AS CreatedRole,
							tmn.TerritoryName AS Territory,
							prj.TeamName AS Team,
							prj.CustomerName AS Doctor,
							prj.CustomerCity AS City,
							ddp.AcademicSpeciality AS AcademicService,
							ddp.Honorarium,
							ddp.NoofMonths AS NoOfInstallement,
							ddp.MonthlyInstallments,
							prj.ProjectDuration AS DASDuration,
							prod.Product AS Product,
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
							SS_Product_Setup prod ON pp.ProductId = prod.ProductID
						)
						SELECT
							DasId,
							ProjectId,
							CreatedOn,
							ApprovalStatus,
							ProductId,
							CreatedRole,
							Territory,
							Team,
							Doctor,
							City,
							AcademicService,
							Honorarium,
							NoOfInstallement,
							MonthlyInstallments,
							DASDuration,
							Product
						FROM
							LatestProjects
						WHERE
							rn = 1;
		END
		ELSE IF @enDasFilter = 2
		BEGIN
			WITH LatestProjects AS (
						SELECT 
							ddp.DasId, 
							ddp.ProjectId, 
							ddp.CreatedOn,
							prj.ProjectStatusId AS ApprovalStatus,
							pp.ProductId,
							prj.UserRole AS CreatedRole,
							tmn.TerritoryName AS Territory,
							prj.TeamName AS Team,
							prj.CustomerName AS Doctor,
							prj.CustomerCity AS City,
							ddp.AcademicSpeciality AS AcademicService,
							ddp.Honorarium,
							ddp.NoofMonths AS NoOfInstallement,
							ddp.MonthlyInstallments,
							prj.ProjectDuration AS DASDuration,
							prod.Product AS Product,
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
							SS_Product_Setup prod ON pp.ProductId = prod.ProductID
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
							) 
						)
						SELECT
							DasId,
							ProjectId,
							CreatedOn,
							ApprovalStatus,
							ProductId,
							CreatedRole,
							Territory,
							Team,
							Doctor,
							City,
							AcademicService,
							Honorarium,
							NoOfInstallement,
							MonthlyInstallments,
							DASDuration,
							Product
						FROM
							LatestProjects
						WHERE
							rn = 1;

		END
		ELSE
		BEGIN
			WITH LatestProjects AS (
						SELECT 
							ddp.DasId, 
							ddp.ProjectId, 
							ddp.CreatedOn,
							prj.ProjectStatusId AS ApprovalStatus,
							pp.ProductId,
							prj.UserRole AS CreatedRole,
							tmn.TerritoryName AS Territory,
							prj.TeamName AS Team,
							prj.CustomerName AS Doctor,
							prj.CustomerCity AS City,
							ddp.AcademicSpeciality AS AcademicService,
							ddp.Honorarium,
							ddp.NoofMonths AS NoOfInstallement,
							ddp.MonthlyInstallments,
							prj.ProjectDuration AS DASDuration,
							prod.Product AS Product,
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
							SS_Product_Setup prod ON pp.ProductId = prod.ProductID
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
							) 
						)
						SELECT
							DasId,
							ProjectId,
							CreatedOn,
							ApprovalStatus,
							ProductId,
							CreatedRole,
							Territory,
							Team,
							Doctor,
							City,
							AcademicService,
							Honorarium,
							NoOfInstallement,
							MonthlyInstallments,
							DASDuration,
							Product
						FROM
							LatestProjects
						WHERE
							rn = 1;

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
CREATE TABLE DAS_DD_TransactionLogTAB (
    ID int IDENTITY(1,1) PRIMARY KEY,
	Code nVarchar(255),
    EmpId int NOT NULL,
    DataEntryDateTime DATETIME,
    EmpRole nVarchar(255),
	Status int,
	FormId int
);
GO
Create Procedure [dbo].[Get_UserWiseDAS_SP_ForWEB]
@EmpId int,
@ProjectStatusIds varchar(50)
AS 
BEGIN

	DECLARE @Xml AS XML = CAST(('<X>' + REPLACE(@ProjectStatusIds, ',', '</X><X>') + '</X>') AS XML);

	With ListingDas As(
	Select 
		DAS_DD_DASProject.DASId ,
		DAS_DD_DASProject.ProjectStatusId as ApprovalStatus, 
		DAS_DD_DASProject.CreatedOn ,
		vEmployeeAll.Name as CreatedBy ,
		tblTerritoryMasterNew.TerritoryName as Territory,
		tblTerritoryMasterNew.TerritoryId as TerritoryId,
		vEmployeeAll.Active as CreaterEmployeeStatus,
		DAS_DD_Project.UserRole as CreatedRole	,
		SS_Team.Name as Team, 
		DAS_DD_Project.TeamId as TeamId, 
		DAS_DD_ProjProduct.ProductId ,
		DAS_DD_DASProject.CustomerName as Doctor , 
		DAS_DD_DASProject.CustomerCity as City , 
		DAS_DD_DASProject.AcademicSpeciality  AS AcademicService, 
		DAS_DD_DASProject.Honorarium , 
		DAS_DD_DASProject.NoofMonths  AS NoOfInstallement, 
		DAS_DD_DASProject.MonthlyInstallments,
		DAS_DD_Project.ProjectDuration AS DASDuration,
		SS_Product_Setup.Product AS Product,
		
		ROW_NUMBER() OVER (PARTITION BY DAS_DD_DASProject.DasId ORDER BY DAS_DD_DASProject.CreatedOn DESC) AS rn

	from DAS_DD_DASProject
	INNER JOIN DAS_DD_Project  ON DAS_DD_Project.ProjectId = DAS_DD_DASProject.ProjectId
	INNER JOIN tblTerritoryMasterNew  ON tblTerritoryMasterNew.TerritoryId = DAS_DD_DASProject.TerritoryId
	INNER JOIN SS_Team  ON SS_Team.TeamId = DAS_DD_Project.TeamId
	INNER JOIN vEmployeeAll  ON vEmployeeAll.EmpId = DAS_DD_Project.CreatedBy
	INNER JOIN DAS_DD_ProjProduct  ON DAS_DD_ProjProduct.ProjectId = DAS_DD_Project.ProjectId
	INNER JOIN SS_Product_Setup  ON SS_Product_Setup.ProductId = DAS_DD_ProjProduct.ProductID
	INNER JOIN DAS_DD_TransactionLogTAB  ON DAS_DD_TransactionLogTAB.Code = DAS_DD_DASProject.DASId
	Where DAS_DD_DASProject.ProjectStatusId in (SELECT N.value('.', 'INT') AS Value FROM @Xml.nodes('X') AS T(N) WHERE ISNUMERIC(N.value('.', 'VARCHAR(MAX)')) = 1) 
	And SS_Product_Setup.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup)
	AND DAS_DD_TransactionLogTAB.EmpId = @EmpId
	)
	SELECT
			DASId,
			ApprovalStatus,
			CreatedOn,
			CreatedBy
			ProductId,
			CreatedRole,
			TerritoryId
			Territory,
			TeamId,
			Team,
			Doctor,
			City,
			AcademicService,
			Honorarium,
			NoOfInstallement,
			MonthlyInstallments,
			DASDuration,
			Product
		FROM
			ListingDas
		WHERE
			rn = 1
END
GO