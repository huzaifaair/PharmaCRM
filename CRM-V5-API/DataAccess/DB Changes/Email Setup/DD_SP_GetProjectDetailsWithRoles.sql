USE [PharmaCRM]
GO

IF OBJECT_ID('dbo.DD_SP_GetProjectDetailsWithRoles', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetProjectDetailsWithRoles
END
GO

CREATE PROCEDURE DD_SP_GetProjectDetailsWithRoles
    @DASId INT
AS
BEGIN
    DECLARE @LastRole NVARCHAR(50);

    -- Get the last Role from GetApprovalAuthoritiesRole_DD function
    SELECT TOP 1 @LastRole = Role
    FROM GetApprovalAuthoritiesRole_DD(@DASId)
    ORDER BY (SELECT NULL) DESC;

    -- Query to get project details and other information
    SELECT 
        P.DASId,
        (SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DP.CreatedBy) AS CreatedBy,
        DP.RequestCreatedOn AS CreatedOn,
        DP.CustomerName,
        DP.CustomerCity, 
        P.AcademicSpeciality,
        P.Honorarium, 
        ISNULL((SELECT TOP 1 Name FROM SS_TEAM WHERE TeamId = P.TeamId), '') AS TeamName,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SPO' AND Code = P.DASId AND FormId = 2)), '') AS SPO,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'DSM' AND Code = P.DASId AND FormId = 2)), '') AS DSM,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'SM' AND Code = P.DASId AND FormId = 2)), '') AS SM,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'BUH' AND Code = P.DASId AND FormId = 2)), '') AS BUH,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamHead' AND Code = P.DASId AND FormId = 2)), '') AS TeamHead,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = (SELECT TOP 1 EmpId FROM DAS_DD_TransactionLogTAB WHERE EmpRole = 'TeamDirector' AND Code = P.DASId AND FormId = 2)), '') AS TeamDirector,
        ISNULL(DV.VerificationDoneon, '') AS VerificationDoneon,
        ISNULL((SELECT TOP 1 Name FROM vEmployeeAll WHERE EmpId = DV.VerificationDoneby), '') AS VerificationDoneby
    FROM 
        DAS_DD_DASProject AS P 
    LEFT JOIN 
        DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
    LEFT JOIN 
        DAS_DD_DASVerificationTable AS DV ON DV.DAS_ID = P.DASId
    WHERE 
        P.DASId = @DASId
    GROUP BY  
        P.DASId, DP.CreatedBy, DP.RequestCreatedOn, DP.CustomerName, DP.CustomerCity, 
        P.AcademicSpeciality, P.Honorarium, P.TeamId, DV.VerificationDoneon, DV.VerificationDoneby;
END;
