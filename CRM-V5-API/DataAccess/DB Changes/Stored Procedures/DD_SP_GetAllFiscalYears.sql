IF OBJECT_ID('dbo.DD_SP_GetAllFiscalYears', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetAllFiscalYears
END
GO

Create Procedure DD_SP_GetAllFiscalYears
AS
BEGIN
	Select  (CONVERT(varchar(100), FiscalYearFromDate  , 103) + ' - ' + CONVERT(varchar(100), FiscalYearToDate  , 103)) as AnnualYear From SS_FiscalYear
END
Go
