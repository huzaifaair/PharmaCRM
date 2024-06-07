IF OBJECT_ID('dbo.DD_SP_UpdateProjMedicalAndHistory', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateProjMedicalAndHistory
END
GO


CREATE PROCEDURE DD_SP_UpdateProjMedicalAndHistory
    @ProjMedId INT,
    @ProjectId INT,
    @City NVARCHAR(255),
    @Chemists NVARCHAR(255),
    @SalesShare DECIMAL(18, 2),
    @Brick NVARCHAR(255),
    @AddedBy NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    -- Update DAS_DD_ProjMedical
    UPDATE DAS_DD_ProjMedical
    SET
        CityId = @City,
        MedicalStoreId = @Chemists,
        SalesShare = @SalesShare,
        Brick = @Brick
    WHERE
        DAS_DD_ProjMedicalId = @ProjMedId
        AND ProjectId = @ProjectId;

    -- Update DAS_DD_ProjMedicalHistory
    UPDATE DAS_DD_ProjMedicalHistory
    SET
        City = @City,
        MedicalStore = @Chemists,
        SalesShare = @SalesShare,
        Brick = @Brick,
        AddedBy = @AddedBy
    WHERE
        ProjMedId = @ProjMedId
        AND ProjectId = @ProjectId;
END
GO

