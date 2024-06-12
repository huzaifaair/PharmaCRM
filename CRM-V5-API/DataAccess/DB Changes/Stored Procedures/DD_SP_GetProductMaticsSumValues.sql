IF OBJECT_ID('dbo.DD_SP_GetProductMaticsSumValues', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProductMaticsSumValues
END
GO

CREATE PROCEDURE DD_SP_GetProductMaticsSumValues
    @ProjectId INT
AS
BEGIN
    ;WITH ProductsDetails AS (
        SELECT 
            CAST(Proj.RequestCreatedOn AS DATE) AS RequestCreatedOnDate, 
            CAST(GETDATE() AS DATE) AS CurrentDate, 
            Proj.ProjectDuration, 
            prod.ProductId, 
            prod.Value AS PlannedRate
        FROM DAS_DD_Project AS Proj
        INNER JOIN DAS_DD_ProjProduct AS prod ON Proj.ProjectId = prod.ProjectId
        WHERE Proj.ProjectId = @ProjectId
    )

    SELECT 
        DATEPART(YEAR, s.InvoiceDate) AS InvoiceYear,
        DATEPART(MONTH, s.InvoiceDate) AS InvoiceMonth,
        SUM(s.Rate) AS ActualRate,
        pd.PlannedRate,
        DATEDIFF(month, pd.RequestCreatedOnDate, pd.CurrentDate) AS DurationInMonths
    FROM Ss_vw_sales AS s
    INNER JOIN ProductsDetails AS pd ON s.[3S ProductID] = pd.ProductId
    WHERE CAST(s.InvoiceDate AS DATE) BETWEEN pd.RequestCreatedOnDate AND pd.CurrentDate
    GROUP BY 
        DATEPART(YEAR, s.InvoiceDate),
        DATEPART(MONTH, s.InvoiceDate),
        pd.RequestCreatedOnDate, 
        pd.CurrentDate,
        pd.PlannedRate
    ORDER BY 
        InvoiceYear, 
        InvoiceMonth;
END
