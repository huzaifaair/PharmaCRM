IF OBJECT_ID('dbo.DD_SP_GetPoliciesMasterOrDetail', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPoliciesMasterOrDetail
END
GO

CREATE PROCEDURE DD_SP_GetPoliciesMasterOrDetail
@PolicyId int
AS
BEGIN
	Select pol.Settings, emp.Name, pol.DataEntryEditDateTime From DAS_DD_PoliciesDetailTAB pol
	JOIN vEmployeeAll emp ON pol.DataEntryEditUserId = emp.EmpId
	Where PolicyId = @PolicyId
END
GO
