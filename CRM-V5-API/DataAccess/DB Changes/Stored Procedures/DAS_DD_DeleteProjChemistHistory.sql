IF OBJECT_ID('dbo.DAS_DD_DeleteProjChemistHistory', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_DeleteProjChemistHistory
END
GO

CREATE PROCEDURE DAS_DD_DeleteProjChemistHistory
    @Id INT
AS
BEGIN
    DELETE FROM DAS_DD_ProjChemistHistory
    WHERE Id = @Id;
END;
GO

