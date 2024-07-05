IF OBJECT_ID('dbo.DD_SP_GetTotalSalesTarget', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTotalSalesTarget
END
GO

CREATE PROCEDURE DD_SP_GetTotalSalesTarget
@ProjectId INT
AS
BEGIN
	SELECT SUM(Value)AS TotalSalesTarget FROM  DAS_DD_ProjProduct 
	WHERE ProjectId = @ProjectId
END
