IF OBJECT_ID('dbo.DD_SP_CreateDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_CreateDAS
END
GO


CREATE PROCEDURE DD_SP_CreateDAS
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
    @PaymentMode INT = NULL, 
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
	@Quotation NVARCHAR(MAX),
    @DASID INT OUTPUT
AS
BEGIN
	IF OBJECT_ID('tempdb..#TempVendor') IS NOT NULL
	BEGIN
		DROP TABLE #TempVendor;
	END
	BEGIN TRY
		CREATE TABLE #TempVendor
		(
			Vendorname NVARCHAR(255),
			Amount DECIMAL(18, 2),
			IsRecommended BIT,
			FilePath NVARCHAR(MAX),
			DASId INT,
		);
		PRINT 'Create DAS started'
		BEGIN TRANSACTION aa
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
		PRINT 'DAS ID: ' + CAST(@DASID as varchar)

		IF @Quotation IS NOT NULL
		BEGIN
			PRINT 'Adding Project Products Started'
			SET @Quotation = REPLACE(@Quotation, '<?xml version="1.0" encoding="utf-16"?>', '');

			DECLARE @XMLData XML = @Quotation;
			-- Extract and insert data into the temp table
			INSERT INTO #TempVendor (Vendorname, Amount, IsRecommended, FilePath, DASId)
			SELECT Quotation.value('(Vendorname)[1]', 'NVARCHAR(255)') AS Vendorname, Quotation.value('(Amount)[1]', 'DECIMAL(18, 2)') AS Amount,
				CASE WHEN Quotation.value('(IsRecommended)[1]', 'BIT') = 1 THEN 1 ELSE 0 END AS IsRecommended,
				ISNULL(Quotation.value('(File)[1]', 'NVARCHAR(MAX)'), '') AS FilePath, @DASID AS DASId
			FROM @XMLData.nodes('/ArrayOfQuotation/Quotation') AS XMLTable(Quotation);

			INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, IsRecommended, FilePath, DASId) 
			Select * from #TempVendor

			DROP TABLE #TempVendor
		END
		COMMIT TRANSACTION aa;
		PRINT 'Create DAS ended successfully'

	END TRY
	BEGIN CATCH
		-- Check if there is an active transaction to rollback
		IF XACT_STATE() <> 0
		BEGIN
			ROLLBACK TRANSACTION aa;
			PRINT 'Create DAS ended with error'

		END
	END CATCH;
END
GO

