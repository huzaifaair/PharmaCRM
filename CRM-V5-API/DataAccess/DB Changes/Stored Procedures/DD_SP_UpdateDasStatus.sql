IF OBJECT_ID('dbo.DD_SP_UPDATEDASSTATUS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_UPDATEDASSTATUS
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_UPDATEDASSTATUS
 @DASId INT,
 @ProjectStatusId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RowCount INT;

    UPDATE [DAS_DD_DASProject]
    SET ProjectStatusId = @ProjectStatusId
    WHERE DASId = @DASId;

    SET @RowCount = @@ROWCOUNT;

    IF @RowCount > 0
    BEGIN
        EXEC DD_SP_GETDAS @DASId
    END
    ELSE
    BEGIN
       SELECT TOP 0 * FROM [DAS_DD_DASProject]
    END
END
GO

