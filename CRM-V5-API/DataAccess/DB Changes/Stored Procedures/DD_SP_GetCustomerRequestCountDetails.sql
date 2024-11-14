IF OBJECT_ID('dbo.DD_SP_GetCustomerRequestCountDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetCustomerRequestCountDetails
END
GO

CREATE PROCEDURE DD_SP_GetCustomerRequestCountDetails
    @CustomerCode INT,
    @ReqType INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @ReqType = 2
    BEGIN
        SELECT DASId, DASCode, CreatedOn
        FROM DAS_DD_DASProject
        WHERE CustomerCode = @CustomerCode 
          AND ProjectStatusId IN (1, 2, 4, 5, 6, 7);
    END
    ELSE
    BEGIN
        SELECT DASId, DASCode, CreatedOn
        FROM DAS_DD_DASProject
        WHERE CustomerCode = @CustomerCode 
          AND ProjectStatusId IN (3);
    END
END;
