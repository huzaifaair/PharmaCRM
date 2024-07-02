IF OBJECT_ID('dbo.DAS_DD_ProductsDetailsForReport', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_ProductsDetailsForReport
END
GO

CREATE PROCEDURE DAS_DD_ProductsDetailsForReport
    @ProjectId INT
AS
BEGIN
    IF OBJECT_ID('tempdb..#products') IS NOT NULL
    BEGIN
        DROP TABLE #products;
    END

    SELECT ProductId 
    INTO #products 
    FROM DAS_DD_ProjProduct 
    WHERE ProjectId = @ProjectId;

    SELECT s.ProductID, s.Product 
    FROM SS_Product_Setup AS s
    INNER JOIN #products AS p
        ON s.ProductID = p.ProductId
    GROUP BY s.ProductID, s.Product;

    DROP TABLE #products;
END
