IF OBJECT_ID('dbo.DD_SP_GetClosingDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetClosingDAS
END
GO

CREATE PROCEDURE DD_SP_GetClosingDAS 
AS
BEGIN
Select P.DASId,  P.CreatedBy,P.CreatedOn, E.Active, DP.UserRole, DP.TeamName,DP.CustomerName,DP.CustomerCity, B.Brick , P.AcademicSpeciality,
 P.Honorarium, (SELECT SUM(COALESCE(PP.Value, 0)) FROM DAS_DD_ProjProduct AS PP WHERE PP.ProjectId = P.ProjectId) as Salestarget, P.DsDuration,
 (SELECT DATEDIFF(MONTH, DP.RequestCreatedOn, GETDATE())) AS DurationPassed,DP.TrackingRequest,
 (SELECT Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP(1) EmpId FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC )) as ApprovedBy,
 (Select TOP(1) DataEntryDateTime From DAS_DD_TransactionLogTAB Where code = P.DASId and Status = 3 Order by DataEntryDateTime DESC ) as ApprovedOn
 , P.ClosedBy, P.ClosedOn, P.ClosingReason, P.IsDASClosed, 
 (Select TerritoryName from tblTerritoryMasterNew Where TerritoryId = P.TerritoryId) as Territory,
 DP.CustomerCode,  (SELECT STRING_AGG(SP.Product, ', ') 
     FROM DAS_DD_ProjProduct AS PP 
     JOIN SS_Product_Setup AS SP ON PP.ProductId = SP.ProductId 
     WHERE PP.ProjectId = P.ProjectId) AS ProductNames

FROM DAS_DD_DASProject AS P 
LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
LEFT JOIN  DAS_DD_ProjProduct AS PP ON PP.ProjectId = P.ProjectId
LEFT JOIN  vEmployeeAll AS E ON DP.CreatedBy = E.EmpId
LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
LEFT JOIN  SS_Brick AS B ON B.BrickID = R.BrickID
END
GO