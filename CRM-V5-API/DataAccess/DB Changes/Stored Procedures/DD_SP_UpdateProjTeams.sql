IF OBJECT_ID('dbo.DD_SP_UpdateProjTeams', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UpdateProjTeams
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_UpdateProjTeams
    @FK_TeamId INT,
    @EmployeeId INT,
    @FK_DAS_DD_ProjectId INT)
AS
BEGIN
	UPDATE DAS_DD_ProjTeams
    SET FK_TeamId = @FK_TeamId,
        EmployeeId = @EmployeeId
    WHERE FK_DAS_DD_ProjectId = @FK_DAS_DD_ProjectId;
END
GO

