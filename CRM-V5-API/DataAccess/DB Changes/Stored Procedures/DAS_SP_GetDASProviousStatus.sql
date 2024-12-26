IF OBJECT_ID('dbo.DAS_SP_GetDASProviousStatus', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_SP_GetDASProviousStatus
END
GO

CREATE PROCEDURE DAS_SP_GetDASProviousStatus 
    @DASId INT = NULL
AS
BEGIN
	WITH RankedTransactions AS (
		SELECT *, ROW_NUMBER() OVER (ORDER BY ID DESC) AS RowNum
		FROM DAS_DD_TransactionLogTAB
		WHERE Code = @DASId AND FormId = 2
	),
	RowCountCheck AS (
		SELECT COUNT(*) AS TotalRows FROM RankedTransactions
	)
	SELECT Status, emp.Name FROM RankedTransactions tr
	INNER JOIN vEmployeeAll emp ON emp.EmpId = tr.EmpId
	WHERE RowNum = CASE 
                WHEN (SELECT TotalRows FROM RowCountCheck) = 1 THEN 0 -- Invalid RowNum to return empty
                WHEN (SELECT TOP 1 tr.EmpRole FROM RankedTransactions WHERE RowNum = 1) = 'PM' THEN 2
                ELSE 1
             END;
END
GO
