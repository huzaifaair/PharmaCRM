

IF OBJECT_ID('dbo.DAS_DD_UpdateProjChemistHistory', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_UpdateProjChemistHistory
END
GO

CREATE PROCEDURE DAS_DD_UpdateProjChemistHistory
    @Id INT,
    @ProjMedId INT,
    @ProjectId INT,
    @MedicalStore NVARCHAR(255),
    @SalesShare DECIMAL(18,2),
    @City NVARCHAR(255),
    @Brick NVARCHAR(255),
    @AddedOn DATETIME,
    @AddedBy NVARCHAR(255)
AS
BEGIN
    UPDATE DAS_DD_ProjChemistHistory
    SET ProjMedId = @ProjMedId,
        ProjectId = @ProjectId,
        MedicalStore = @MedicalStore,
        SalesShare = @SalesShare,
        City = @City,
        Brick = @Brick,
        AddedOn = @AddedOn,
        AddedBy = @AddedBy
    WHERE Id = @Id;
END;
GO