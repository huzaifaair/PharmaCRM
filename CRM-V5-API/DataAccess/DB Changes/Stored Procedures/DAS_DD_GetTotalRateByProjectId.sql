IF OBJECT_ID('dbo.DAS_DD_GetTotalRateByProjectId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_GetTotalRateByProjectId
END
GO

CREATE PROCEDURE DAS_DD_GetTotalRateByProjectId
    @ProjectId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TotalRate DECIMAL(18, 2);

    SELECT @TotalRate = COALESCE(SUM(s.Rate), 0)
    FROM [PharmaCRM].[dbo].[SS_Vw_Sales] s
    JOIN DAS_DD_ProjProduct pp ON s.[3S ProductID] = pp.ProductId
    JOIN DAS_DD_Project p ON pp.ProjectId = p.ProjectId
    WHERE s.InvoiceDate BETWEEN p.RequestCreatedOn AND GETDATE()
      AND pp.ProjectId = @ProjectId;

    SELECT @TotalRate AS TotalRate;
END;
