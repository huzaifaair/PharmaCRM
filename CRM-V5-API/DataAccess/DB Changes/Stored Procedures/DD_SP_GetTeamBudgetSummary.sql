IF OBJECT_ID('dbo.DD_SP_GetTeamBudgetSummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamBudgetSummary
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetTeamBudgetSummary
	@TeamID INT 
AS
BEGIN
	SELECT * FROM DAS_DD_TeamBudgetSummary WHERE TeamID = @TeamID
END
GO