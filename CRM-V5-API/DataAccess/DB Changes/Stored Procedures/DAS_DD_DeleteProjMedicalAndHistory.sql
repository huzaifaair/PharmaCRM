IF OBJECT_ID('dbo.DAS_DD_DeleteProjMedicalAndHistory', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_DeleteProjMedicalAndHistory
END
GO


CREATE PROCEDURE DAS_DD_DeleteProjMedicalAndHistory
    @ProjMedId INT,
    @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Delete from DAS_DD_ProjMedical
    DELETE FROM DAS_DD_ProjMedical
    WHERE
        DAS_DD_ProjMedicalId = @ProjMedId
        AND ProjectId = @ProjectId;

    -- Delete from DAS_DD_ProjMedicalHistory
    DELETE FROM DAS_DD_ProjMedicalHistory
    WHERE
        ProjMedId = @ProjMedId
        AND ProjectId = @ProjectId;
END
GO
