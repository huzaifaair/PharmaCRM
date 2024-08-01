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
		--For Pending Project
		WITH ProjectData AS (
				 SELECT 
				P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID, cp.ProductId AS CP_ID, cp.ProductName AS CP_NAME, cp.Units AS CP_Units, 
				tr.TerritoryName, P.SPO_Name, P.RequestCreatedOn, P.CustomerName, P.CustomerSpeciality, P.CustomerCity, 
				SS_Product_Setup.Product, Pr.Units AS Pr_Units, Pr.Value, st.Name,
				ROW_NUMBER() OVER (PARTITION BY P.ProjectId ORDER BY SS_Product_Setup.FiscalYearToDate DESC) AS row_num
				FROM DAS_DD_Project AS P
				LEFT JOIN DAS_DD_ProjProduct Pr ON P.ProjectId = Pr.ProjectId
				LEFT JOIN DAS_DD_ProjTeams Prt ON P.ProjectId = Prt.FK_DAS_DD_ProjectId
				LEFT JOIN DAS_DD_CompetitorProduct cp ON cp.ProductId = Pr.ProductId AND cp.ProjectId = Pr.ProjectId
				LEFT JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
				LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
				LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
				LEFT JOIN SS_Team St ON t.FK_TeamId = St.TeamId
				WHERE P.ProjectStatusId = @Status
				AND SS_Product_Setup.FiscalYearToDate = (
					SELECT MAX(FiscalYearToDate) 
					FROM SS_Product_Setup 
					WHERE SS_Product_Setup.ProductID = Pr.ProductId
					)
				)
		SELECT 'PendingProject' AS DashboardType,
			COUNT(*) AS Count
		FROM ProjectData
		WHERE row_num = 1

		UNION ALL

        SELECT 'PendingDAS' AS DashboardType,
		COUNT(*) AS Count
		FROM DAS_DD_DASProject AS d
		INNER JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
		INNER JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
		INNER JOIN SS_Team as team ON pro.TeamId = team.TeamId
		INNER JOIN DAS_DD_DASVendorQuotation v on d.DASId = v.DASId
		WHERE d.ProjectStatusId = @status

		UNION ALL

		SELECT 'PendingConsent' AS DashboardType,
			COUNT(DISTINCT das.DASId) AS Count
		FROM DAS_DD_DASProject das
		WHERE das.ProjectStatusId = 3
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
GO


