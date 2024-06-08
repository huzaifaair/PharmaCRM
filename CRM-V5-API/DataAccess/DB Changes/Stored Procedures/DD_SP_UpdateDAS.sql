IF OBJECT_ID('dbo.DD_SP_UpdateDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateDAS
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