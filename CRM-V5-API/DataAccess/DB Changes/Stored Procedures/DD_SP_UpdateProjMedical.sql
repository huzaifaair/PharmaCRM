
-- added by : Muhammad Shoaib on 26 March 2024
IF OBJECT_ID('dbo.DD_SP_UpdateProjMedical', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateProjMedical
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_UpdateProjMedical
    @SalesShare DECIMAL(18, 2),
    @MedicalStoreId INT,
    @ProjectId INT
AS
BEGIN
	 UPDATE DAS_DD_ProjMedical
    SET SalesShare = @SalesShare,
        MedicalStoreId = @MedicalStoreId
    WHERE ProjectId = @ProjectId;
END
GO

