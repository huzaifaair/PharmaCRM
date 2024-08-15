IF OBJECT_ID('dbo.DD_SP_GetTeamProductSales', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamProductSales
END
GO

CREATE PROCEDURE DD_SP_GetTeamProductSales
    @TeamID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Step 2.1: Create a temporary table to store the last 6 months
    WITH Last6Months AS (
        SELECT FORMAT(DATEADD(MONTH, -6, GETDATE()), 'MMM yy') AS month_year
        UNION ALL
        SELECT FORMAT(DATEADD(MONTH, -5, GETDATE()), 'MMM yy')
        UNION ALL
        SELECT FORMAT(DATEADD(MONTH, -4, GETDATE()), 'MMM yy')
        UNION ALL
        SELECT FORMAT(DATEADD(MONTH, -3, GETDATE()), 'MMM yy')
        UNION ALL
        SELECT FORMAT(DATEADD(MONTH, -2, GETDATE()), 'MMM yy')
        UNION ALL
        SELECT FORMAT(DATEADD(MONTH, -1, GETDATE()), 'MMM yy')
    ),

    -- Step 2.2: Retrieve ProductIDs for the given TeamID
    TeamProducts AS (
        SELECT ProductID 
        FROM SS_Employee_Product_AssociationNew 
        WHERE TeamID = @TeamID
    )
    -- Step 2.3: Join the tables and calculate the sum of units
SELECT 
    tp.ProductID,
	(select Product from SS_Product_Setup Where ProductID = tp.ProductID group by Product) as ProductName,
    lm.month_year,
    SUM(s.Units) AS total_units,
    SUM(s.Rate) AS total_rate
FROM 
    Last6Months lm
CROSS JOIN 
    TeamProducts tp
LEFT JOIN 
    [PharmaCRM].[dbo].[SS_Vw_Sales] s 
    ON tp.ProductID = s.[3S ProductID] 
    AND FORMAT(s.InvoiceDate, 'MMM yy') = lm.month_year
WHERE 
    s.InvoiceDate >= DATEADD(MONTH, -6, GETDATE())  -- Ensure filtering by date range
GROUP BY 
    tp.ProductID, 
    lm.month_year
ORDER BY 
    tp.ProductID, 
    lm.month_year DESC;
END;
