IF OBJECT_ID('dbo.DAS_DD_CreateProjChemistHistory', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_CreateProjChemistHistory
END
GO


CREATE PROCEDURE DAS_DD_CreateProjChemistHistory
    @ProjectId INT,
    @MedicalStoreId VARCHAR(8),
    @SalesShare DECIMAL(5, 2),
    @CityId VARCHAR(100) = NULL,
    @Brick VARCHAR(100) = NULL,
    @AddedBy NVARCHAR(255)
AS
BEGIN
  SET NOCOUNT ON;
 DECLARE @NewProjMedIdTable TABLE (DAS_DD_ProjMedicalId INT);

    -- Insert into DAS_DD_ProjMedical and capture the new ID
    INSERT INTO DAS_DD_ProjMedical (ProjectId, MedicalStoreId, SalesShare, CityId, Brick)
    OUTPUT INSERTED.DAS_DD_ProjMedicalId INTO @NewProjMedIdTable
    VALUES (@ProjectId, @MedicalStoreId, @SalesShare, @CityId, @Brick);

	  -- Retrieve the new ID from the table variable
    DECLARE @NewProjMedId INT;
    SELECT @NewProjMedId = DAS_DD_ProjMedicalId FROM @NewProjMedIdTable;

    -- Insert into DAS_DD_ProjMedicalHistory using the captured ID
    INSERT INTO DAS_DD_ProjMedicalHistory (ProjMedId, ProjectId, MedicalStore, SalesShare, City, Brick, AddedOn, AddedBy)
    VALUES (
        @NewProjMedId,
        @ProjectId,
        @MedicalStoreId,
        @SalesShare,
        @CityId,
        @Brick,
        GETDATE(),  -- Assuming current date and time for AddedOn
        @AddedBy  -- Using the input parameter for AddedBy
    );
END