IF OBJECT_ID('dbo.DD_SP_EditVendorQuotation', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_EditVendorQuotation
END
GO
CREATE PROCEDURE DD_SP_EditVendorQuotation
    @DasId INT, 
    @QuotationXML XML ,
	@EditByUser int
AS
BEGIN
	DECLARE @UserName NVARCHAR(MAX) = (Select Name From vEmployeeAll Where EmpId = @EditByUser) 
    -- Start a transaction
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Step 1: Delete Existing Data
        DELETE FROM DAS_DD_DASVendorQuotation
        WHERE DasId = @DasId;

        -- Step 2: Insert New Data from XML
        INSERT INTO DAS_DD_DASVendorQuotation (Vendorname, Amount, IsRecommended, FilePath, DasId, LastSavedBy, LastSavedOn)
        SELECT
            Quotation.value('(Vendorname)[1]', 'NVARCHAR(MAX)') AS Vendorname,
            Quotation.value('(Amount)[1]', 'DECIMAL(18,2)') AS Amount,
            Quotation.value('(IsRecommended)[1]', 'BIT') AS IsRecommended,
            Quotation.value('(File)[1]', 'NVARCHAR(MAX)') AS FilePath,
            @DasId AS DasId,
			@UserName AS LastSavedBy,
            HCMS.dbo.fn_general_getlocaldatetimeCompanyWise(1) AS LastSavedOn
        FROM @QuotationXML.nodes('/ArrayOfQuotation/Quotation') AS X(Quotation);

        -- Commit the transaction if everything succeeds
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Rollback the transaction in case of an error
        ROLLBACK TRANSACTION;

        -- Optionally, rethrow the error for logging or debugging
        THROW;
    END CATCH
END;
