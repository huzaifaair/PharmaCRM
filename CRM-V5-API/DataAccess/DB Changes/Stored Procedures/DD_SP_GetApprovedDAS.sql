IF OBJECT_ID('dbo.DD_SP_GetApprovedDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetApprovedDAS
END
GO

CREATE PROCEDURE DD_SP_GetApprovedDAS	
@ProjectStatusIds INT = NULL,
@TeamId INT = NULL
AS
BEGIN
	SELECT d.DASId,d.DASCode, d.CreatedOn AS RequestCreatedOn, t.TerritoryName, d.SPO_Name, d.CustomerName,d.CustomerSpeciality,d.CustomerCity ,d.AcademicSpeciality,d.Honorarium, ISNULL(pro.ProjectDuration, 0) as ProjectDuration,
	d.Beneficiary,d.PaymentMode, d.Bankname,d.IBAN,d.PlannedExecutionDate,d.TitleofAccount ,team.Name , 
	(
	 Select top 1 DataEntryDateTime  From DAS_DD_TransactionLogTAB trans 
	 Where trans.Code = d.DASId  And trans.FormId IN ( 6 ,2) And trans.Status = 3
	) as ApprovedOn FROM DAS_DD_DASProject AS d
	LEFT JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
	LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId 
	LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId 
	WHERE d.ProjectStatusId = @ProjectStatusIds
	AND d.TeamId = @TeamId
	AND d.CreatedOn >= DATEFROMPARTS(YEAR(GETDATE()), 7, 1) AND d.CreatedOn <= GETDATE()
	ORDER BY d.DASId DESC
END
GO