IF OBJECT_ID('dbo.DD_SP_DashboardCountTeam', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_DashboardCountTeam
END
GO

CREATE PROCEDURE DD_SP_DashboardCountTeam
    @Status INT = 0,
	@TeamId int
AS
BEGIN
 BEGIN TRY        
        BEGIN			
			SELECT 'PendingDAS' AS DashboardType,
			COUNT(DISTINCT das.DASId) AS Count
			FROM DAS_DD_DASProject das
                INNER JOIN DAS_DD_Project pro ON das.ProjectId = pro.ProjectId
                INNER JOIN DAS_DD_DASVendorQuotation v ON das.DASId = v.DASId
                INNER JOIN tblTerritoryMasterNew t ON pro.TerritoryId = t.TerritoryId
                INNER JOIN SS_Team tm ON pro.TeamId = tm.TeamId
                WHERE das.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
                AND pro.TeamId = @TeamId

			UNION ALL

			SELECT 'PendingProject' AS DashboardType,
			COUNT(DISTINCT P.ProjectId) AS Count
			FROM DAS_DD_Project P
                JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
                JOIN DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
                JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
                JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
                JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
                LEFT JOIN DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
                WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
                AND t.FK_TeamId = @TeamId
                AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId)

			UNION ALL

			SELECT 'PendingConsent' AS DashboardType,
			COUNT(DISTINCT das.DASId) AS Count
			FROM DAS_DD_DASProject das
			WHERE das.ProjectStatusId = 3  AND das.TeamId = @TeamId
			AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId)

			UNION ALL

			SELECT 'PendingPOR' AS DashboardType,
				 COUNT(DISTINCT das.DASId) AS Count
			FROM DAS_DD_DASProject das
			LEFT JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code
			LEFT JOIN SS_Team tm ON das.TeamId = tm.TeamId
			LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
			LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId
			LEFT JOIN DAS_DD_ProjMedical PM ON p.ProjectId = PM.ProjectId
			LEFT JOIN SS_Retailer R ON R.RetailerID = PM.MedicalStoreId
			LEFT JOIN SS_Brick B ON B.BrickID = R.BrickID
			WHERE das.ProjectStatusId = 3 
			AND das.NoofMonths = 1 
			AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.DASId)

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