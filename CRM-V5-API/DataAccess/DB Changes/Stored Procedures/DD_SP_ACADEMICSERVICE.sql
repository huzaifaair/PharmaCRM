IF OBJECT_ID('dbo.DD_SP_ACADEMICSERVICE', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_ACADEMICSERVICE
END
GO

create procedure DD_SP_ACADEMICSERVICE
AS
begin
	set nocount on;
	select *
	from [PharmaCRM].[dbo].[DAS_DD_AcademicService] as d
	inner join [Security].[dbo].[Users] as u on d.ApprovedBy = u.UserID
	order by d.Description
end;
GO

