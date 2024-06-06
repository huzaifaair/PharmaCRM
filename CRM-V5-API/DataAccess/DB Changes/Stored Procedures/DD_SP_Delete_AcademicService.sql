IF OBJECT_ID('dbo.DD_SP_Delete_AcademicService', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_Delete_AcademicService
END
GO

CREATE PROCEDURE DD_SP_Delete_AcademicService
      @Id int
AS
	BEGIN
		Delete From DAS_DD_AcademicService
		Where Id = @Id
		Select 1 as IsDeleted
	END
GO