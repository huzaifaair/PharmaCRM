IF OBJECT_ID('dbo.DAS_SP_GetDASTeamBudget', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_SP_GetDASTeamBudget
END
GO

CREATE PROCEDURE DAS_SP_GetDASTeamBudget 
    @TeamId INT = NULL
AS
BEGIN
	SELECT BudgetRps FROM DAS_DD_AnnualBudget_Teams
	WHERE TeamId = @TeamId
	AND CONVERT(DATE, LEFT(FiscalYear, CHARINDEX(' - ', FiscalYear) - 1), 103) <= GETDATE()
	AND  CONVERT(DATE, SUBSTRING(FiscalYear, CHARINDEX(' - ', FiscalYear) + 3, LEN(FiscalYear)), 103) >= GETDATE()
	
	Select SUM(Honorarium) as ApprovedDAS from DAS_DD_DASProject Where ProjectStatusId = 3 AND TeamId = @TeamId AND CreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1)
	Select SUM(Honorarium) as PendingDAS from DAS_DD_DASProject Where ProjectStatusId IN (1,2,4,5,6,7) AND TeamId = @TeamId AND CreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1)
END
GO

DAS_SP_GetDASTeamBudget 13
