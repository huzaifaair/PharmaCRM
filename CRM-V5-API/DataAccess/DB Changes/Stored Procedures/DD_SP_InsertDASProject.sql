IF OBJECT_ID('dbo.DD_SP_InsertDASProject', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDASProject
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
    @PlannedExecutionDate NVARCHAR(100),
    @Honorarium DECIMAL(18, 2),
    @NoofMonths INT,
    @MonthlyInstallments DECIMAL(18, 2),
    @Beneficiary INT, 
    @PaymentMode INT, 
	@Bankname NVARCHAR(100),
    @IBAN NVARCHAR(50),
    @TitleofAccount NVARCHAR(100),
    @CreatedBy INT,
	@UserRole NVARCHAR(100),
    @ProjectStatusId INT,
    @CreatedOn DATETIME,
    @ProjectId INT,
	@TeamId INT ,
	@DasCode VARCHAR(100),
    @DASID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_DASProject (
        TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, PendingCount, ApprovedCount, AcademicSpeciality, PlannedExecutionDate, 
        Honorarium, NoofMonths, MonthlyInstallments, Beneficiary, PaymentMode, Bankname, IBAN, TitleofAccount, CreatedBy, ProjectStatusId, CreatedOn, ProjectId, TeamId, UserRole,DASCode
    )
    VALUES (
        @TerritoryId, @SPO_Name, @DoctorName, @DoctorCode, @DoctorSpeciality, @DoctorCity, @PendingCount, @ApprovedCount, @AcademicSpeciality, @PlannedExecutionDate, 
        @Honorarium, @NoofMonths, @MonthlyInstallments, @Beneficiary, @PaymentMode, @Bankname, @IBAN, @TitleofAccount, @CreatedBy, @ProjectStatusId, @CreatedOn, @ProjectId, @TeamId,@UserRole,@DasCode
    );

    SET @DASID = SCOPE_IDENTITY();

END
GO

