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
    @Honorarium DECIMAL,
    @MonthlyInstallments INT,
    @PaymentMode INT = NULL,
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
        Honorarium = @Honorarium,
        MonthlyInstallments = @MonthlyInstallments,
		NoofMonths = @MonthlyInstallments,
        PaymentMode = @PaymentMode,
        Beneficiary = @Beneficiary,
        Bankname = @Bankname,
        IBAN = @IBAN,
        TitleofAccount = @TitleofAccount
    WHERE 
        DASId = @DASId;
END;
GO