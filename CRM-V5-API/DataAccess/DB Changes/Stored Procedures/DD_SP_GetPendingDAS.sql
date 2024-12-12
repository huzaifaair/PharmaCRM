IF OBJECT_ID('dbo.DD_SP_GetPendingDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingDAS
END
GO

CREATE PROCEDURE DD_SP_GetPendingDAS
	@TeamId INT,
	@status INT

AS
BEGIN
	SELECT d.DASId,d.DASCode,pro.RequestCreatedOn, d.TitleofAccount,team.Name, t.TerritoryName, d.SPO_Name, d.CustomerCode , d.CustomerName,d.CustomerSpeciality,d.CustomerCity, 
	d.AcademicSpeciality,d.NoofMonths,d.Honorarium , d.Beneficiary, d.PaymentMode, d.Bankname, d.IBAN,d.TitleofAccount,d.PlannedExecutionDate,d.PendingCount,d.ApprovedCount,
	v.Vendorname,v.Amount,v.IsRecommended,v.FilePath, ISNULL(pro.ProjectDuration,0) as ProjectDuration, pro.ProjectStatusId as projectstatus
	FROM DAS_DD_DASProject AS d
	INNER JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
	INNER JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
	INNER JOIN SS_Team as team ON pro.TeamId = team.TeamId
	INNER JOIN DAS_DD_DASVendorQuotation v on d.DASId = v.DASId
	WHERE 
	--d.TeamId = @TeamId AND 
	d.ProjectStatusId = @status
	ORDER BY d.DASId DESC
END