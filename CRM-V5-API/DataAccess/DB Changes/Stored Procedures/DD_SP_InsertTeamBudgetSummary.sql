IF OBJECT_ID('dbo.DD_SP_InsertTeamBudgetSummary', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertTeamBudgetSummary
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_InsertTeamBudgetSummary
	@Budget DECIMAL,
    @BudgetApprovedDAS DECIMAL,
    @BudgetPendingDAS DECIMAL,
    @AddedOn DATETIME,
    @DataYear INT,
	@TeamID INT 
AS
BEGIN
	INSERT INTO DAS_DD_TeamBudgetSummary (Budget, BudgetApprovedDAS, BudgetPendingDAS, AddedOn, DataYear,TeamID) 
    VALUES (@Budget, @BudgetApprovedDAS, @BudgetPendingDAS, @AddedOn, @DataYear,@TeamID);
END
GO