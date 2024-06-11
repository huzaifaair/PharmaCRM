-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_InsertQuotation', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertQuotation
END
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
	
	