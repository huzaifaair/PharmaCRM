IF OBJECT_ID('dbo.DD_SP_Update_AcademicService', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_Update_AcademicService
END
GO

CREATE PROCEDURE DD_SP_Update_AcademicService
	@Id int = 0,
    @Description nvarchar(max) = '',
    @ApprovedBy nvarchar(max) = '',
    @ApprovedOn DATETIME
AS
BEGIN
    UPDATE DAS_DD_AcademicService
    SET Description = @Description,
        ApprovedBy = @ApprovedBy,
        ApprovedOn = @ApprovedOn
    WHERE Id = @Id;

    SELECT * FROM DAS_DD_AcademicService WHERE Id = @Id;
END
GO
