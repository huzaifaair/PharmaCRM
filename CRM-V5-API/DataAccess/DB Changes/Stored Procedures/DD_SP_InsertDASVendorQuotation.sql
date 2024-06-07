-- added by : Muhammad Shoaib on 03 April 2024

IF OBJECT_ID('dbo.DD_SP_InsertDASVendorQuotation', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertDASVendorQuotation
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_InsertDASVendorQuotation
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

