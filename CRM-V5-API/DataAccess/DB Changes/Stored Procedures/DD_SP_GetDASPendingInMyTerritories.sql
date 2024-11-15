IF OBJECT_ID('dbo.DD_SP_GetDASPendingInMyTerritories', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASPendingInMyTerritories
END
GO

--added by Muhammad Shoaib On 09-May-2024
CREATE PROCEDURE DD_SP_GetDASPendingInMyTerritories
	@EmpID INT
AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
		das.DASId,das.DASCode, t.TerritoryName, pro.SPO_Name, pro.RequestCreatedOn, 
		das.CustomerName, das.CustomerSpeciality, das.CustomerCity, 
		tm.Name AS TeamName, das.AcademicSpeciality, das.Honorarium, 
		das.Beneficiary, das.PaymentMode,das.IBAN,das.TitleofAccount,das.Bankname, v.Vendorname, v.Amount, 
		v.IsRecommended , das.ProjectStatusId

	FROM 
		DAS_DD_DASProject das 
	INNER JOIN DAS_DD_Project pro ON das.ProjectId = pro.ProjectId
	INNER JOIN DAS_DD_DASVendorQuotation v ON das.DASId = v.DASId 
	INNER JOIN tblTerritoryMasterNew t ON pro.TerritoryId = t.TerritoryId
	INNER JOIN SS_Team tm ON pro.TeamId = tm.TeamId
	WHERE das.ProjectStatusId IN (1, 2, 4, 5, 6, 7) AND das.CreatedBy = @EmpID
	ORDER BY das.DASId DESC;

END;
GO
