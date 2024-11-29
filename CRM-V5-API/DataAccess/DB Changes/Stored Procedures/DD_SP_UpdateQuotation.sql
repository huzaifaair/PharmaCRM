-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_UpdateQuotation', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateQuotation
END
GO

CREATE PROCEDURE DD_SP_UpdateQuotation
		@Id INT,
		@Vendorname NVARCHAR(100),
		@Amount DECIMAL(18, 2),
		@IsRecommended BIT,
		@FilePath NVARCHAR(MAX),
		@DASId INT
	AS
	BEGIN
		Update DAS_DD_DASVendorQuotation 
			Set Vendorname = @Vendorname ,
			Amount = @Amount , 
			IsRecommended = @IsRecommended ,
			FilePath = @FilePath 
			Where DASId = @DASId AND Id = @Id
	END 

GO
	