IF OBJECT_ID('dbo.DD_SP_GetClosingDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetClosingDAS
END
GO

CREATE PROCEDURE DD_SP_GetClosingDAS 
AS
BEGIN
SELECT 
    P.DASId,  
    P.ProjectId,  
     (Select Name From vEmployeeALL Where EmpId = P.CreatedBy) as CreatedBy ,
    P.CreatedOn, 
    E.Active, 
    DP.UserRole, 
    DP.TeamName,
    DP.CustomerName,
    DP.CustomerCity, 
    P.AcademicSpeciality,
    P.Honorarium, 
    (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) AS Salestarget, 
    P.DsDuration,
    (SELECT DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE())) AS DurationPassed,
    DP.TrackingRequest,
    (SELECT Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP(1) EmpId FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC )) AS ApprovedBy,
    (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn,
    (Select Name From vEmployeeALL Where EmpId = P.ClosedBy) as ClosedBy, 
    P.ClosedOn, 
    P.ClosingReason, 
    P.IsDASClosed, 
    (SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = P.TerritoryId) AS Territory,
    DP.CustomerCode
INTO #ClosingDASDetails
FROM DAS_DD_DASProject AS P 
LEFT JOIN DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN DAS_DD_ProjProduct AS PP ON PP.ProjectId = P.ProjectId
LEFT JOIN vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
LEFT JOIN DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
GROUP BY P.DASId, P.ProjectId, P.CreatedBy, P.CreatedOn, DP.RequestCreatedOn, E.Active, DP.UserRole, DP.TeamName, P.TerritoryId, DP.CustomerName, DP.CustomerCity, 
    P.AcademicSpeciality, P.Honorarium, P.DsDuration, DP.TrackingRequest, P.ClosedBy, P.ClosedOn, P.ClosingReason, P.IsDASClosed, DP.CustomerCode;

Select *, (SELECT 
    CASE 
        WHEN COUNT(Brick) = 0 OR COUNT(Brick) < COUNT(*) THEN NULL
        ELSE CAST(STRING_AGG(Brick, ', ') AS VARCHAR(MAX))
    END AS Bricks
FROM DAS_DD_ProjMedical AS PM 
WHERE PM.ProjectId = CD.ProjectId AND Brick IS NOT NULL AND Brick <> '') AS Bricks, 
	(SELECT DISTINCT(STRING_AGG(SP.Product, ', '))
      FROM DAS_DD_ProjProduct AS PP 
      JOIN SS_Product_Setup AS SP ON PP.ProductId = SP.ProductId 
        WHERE PP.ProjectId = CD.ProjectId AND YEAR(FiscalYearFromDate) <= YEAR(GETDATE())
  AND YEAR(FiscalYearToDate) >= YEAR(GETDATE())) AS ProductNames
from #ClosingDASDetails as CD

DROP TABLE #ClosingDASDetails

END
GO