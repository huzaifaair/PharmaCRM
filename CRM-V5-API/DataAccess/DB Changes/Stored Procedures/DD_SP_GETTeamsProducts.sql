IF OBJECT_ID('dbo.DD_SP_GETTeamsProducts', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETTeamsProducts
END
GO


CREATE PROCEDURE DD_SP_GETTeamsProducts
  @TeamId INT
AS
BEGIN   
    SELECT P.ProductID, P.Product FROM SS_Employee_Product_AssociationNew TP
	INNER JOIN SS_Product_Setup P ON P.ProductID = TP.ProductID
	Where TP.TeamId = @TeamId
	Group By P.ProductID, P.Product
END;
GO
