IF OBJECT_ID('dbo.DD_SP_InsertDASProjectForWeb', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDASProjectForWeb
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_InsertDASProjectForWeb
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
    @DsDuration NVARCHAR(7),
    @DASId INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

    INSERT INTO [PharmaCRM].[dbo].[DAS_DD_DASProject] (
        AcademicSpeciality, PlannedExecutionDate , Honorarium, NoofMonths, MonthlyInstallments,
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



