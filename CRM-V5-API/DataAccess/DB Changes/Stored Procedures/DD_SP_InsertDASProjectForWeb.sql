IF OBJECT_ID('dbo.DD_SP_InsertDASProjectForWeb', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDASProjectForWeb
END
GO

-- Create the stored procedure
CREATE PROCEDURE [dbo].[DD_SP_InsertDASProjectForWeb]
	@TerritoryId VARCHAR(100),
	@SPO_Name VARCHAR(100),
	@DoctorCode VARCHAR(100),
	@Name VARCHAR(100),
	@Speciality VARCHAR(100),
	@City VARCHAR(100),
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
	@DasCode VARCHAR(50),
	@TeamId INT, 
	@CreatedBy VARCHAR(50),
	@CreatedOn DATETIME = NULL,
    @DASId INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

    INSERT INTO [PharmaCRM].[dbo].[DAS_DD_DASProject] (
        TerritoryId,SPO_Name, CustomerCode,CustomerName,CustomerSpeciality,CustomerCity, AcademicSpeciality, PlannedExecutionDate , Honorarium, NoofMonths, MonthlyInstallments,
        PaymentMode, Beneficiary, Bankname, IBAN, TitleofAccount, ProjectId,
        ProjectStatusId,TeamId,CreatedBy,CreatedOn, DsDuration, DASCode 
    )
    VALUES (
        @TerritoryId,@SPO_Name, @DoctorCode,@Name,@Speciality,@City, @AcademicSpeciality, @PlannedExecutionDate, @Honorarium, @NoofMonths, @MonthlyInstallments,
        @PaymentMode, @Beneficiary, @Bankname, @IBAN, @TitleofAccount, @ProjectId,
        @ProjectStatusId,@TeamId,@CreatedBy, @CreatedOn, @DsDuration, @DasCode
    );
    SET @DASId = SCOPE_IDENTITY();
END
GO




