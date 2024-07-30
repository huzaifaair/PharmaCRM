IF OBJECT_ID('dbo.DD_SP_DashboardAPIs', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DashboardAPIs
END
GO

CREATE PROCEDURE [dbo].[DD_SP_DashboardAPIs]
    @Status INT
AS
BEGIN
    BEGIN TRY        
        BEGIN
             SELECT 'PendingDAS' AS DashboardType,
			COUNT(*) AS Count
		FROM DAS_DD_DASProject
		WHERE ProjectStatusId = @Status

		UNION ALL

		SELECT 'PendingProject' AS DashboardType,
			COUNT(*) AS Count
		FROM DAS_DD_Project
		WHERE ProjectStatusId = @Status

		UNION ALL

		SELECT 'PendingConsent' AS DashboardType,
			COUNT(DISTINCT das.DASId) AS Count
		FROM DAS_DD_DASProject das
		INNER JOIN SS_Team t ON das.TeamId = t.TeamId
		INNER JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		INNER JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code AND trans.Status = 3 AND trans.FormId = 2
		INNER JOIN vEmployeeAll em ON trans.EmpId = em.EmpId
		WHERE das.ProjectStatusId = 3 
		AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId)

		UNION ALL

		SELECT 'PendingPOR' AS DashboardType,
			 COUNT(DISTINCT das.DASId) AS Count
		FROM DAS_DD_DASProject das
		INNER JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused IS NULL 
		INNER JOIN SS_TEAM tm ON das.TeamId = tm.TeamId 
		INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
		INNER JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId 
		INNER JOIN DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId 
		INNER JOIN SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID 
		INNER JOIN SS_Brick br ON ret.BrickID = br.BrickID 
		INNER JOIN DAS_DD_TransactionLogTAB trans ON por.Id = trans.Code AND trans.FormId = 5
		WHERE das.ProjectStatusId = 3           

		UNION ALL

		SELECT 'PendingUnderperforming' AS DashboardType,
			   COUNT(DISTINCT pr.ProjectId) AS Count
		FROM DAS_DD_Project pr
		INNER JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
		INNER JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
		INNER JOIN SS_TEAM t ON pr.TeamId = t.TeamId
		INNER JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
		LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
		LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID 
		LEFT JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId AND rcm.AddedBy = emp.EmpId
		WHERE pr.ProjectId IN (
			SELECT pr.ProjectId
			FROM DAS_DD_Project pr
			INNER JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId 
			WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
			GROUP BY pr.ProjectId
			HAVING COUNT(team.FK_TeamId) = 1
		);

        END        
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT 
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO


