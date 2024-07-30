IF OBJECT_ID('dbo.DD_SP_GetCountByModule', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetCountByModule
END
GO


CREATE PROCEDURE DD_SP_GetCountByModule
@Module INT,
@Type INT,
@Status INT = 0,
@TeamId INT = 0,
@ProjectStatusIds VARCHAR(50) = ''
AS
BEGIN
    BEGIN TRY
        IF (@Module = 1)
        BEGIN
            IF (@Type = 1)
            BEGIN
               -- Pending projects at my end				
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
				SELECT 
					COUNT(*) AS TotalCount
				FROM ProjectData
				WHERE row_num = 1;            
            END
            ELSE IF (@Type = 2)
            BEGIN
                -- Pending projects in my territory
                SELECT COUNT(DISTINCT P.ProjectId) AS TotalCount
                FROM DAS_DD_Project P
                JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
                JOIN DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
                JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
                JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
                JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
                LEFT JOIN DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
                WHERE P.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
                AND t.FK_TeamId = @TeamId
                AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);
            END
            ELSE IF (@Type = 3)
            BEGIN
                -- Approved Projects Count
                SELECT COUNT(DISTINCT P.ProjectId) AS TotalCount
                FROM DAS_DD_Project P
                JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
                JOIN DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
                JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
                JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
                JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
                LEFT JOIN DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
                WHERE P.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ','))
                AND t.FK_TeamId = @TeamId
                AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);
            END
            ELSE IF (@Type = 4)
            BEGIN
                -- Reject Projects Count
                SELECT COUNT(DISTINCT P.ProjectId) AS TotalCount
                FROM DAS_DD_Project P
                JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
                JOIN DAS_DD_ProjProduct prod ON P.ProjectId = prod.ProjectId
                JOIN SS_Product_Setup prs ON prod.ProductId = prs.ProductID
                JOIN DAS_DD_ProjTeams t ON P.ProjectId = t.FK_DAS_DD_ProjectId
                JOIN SS_Team tm ON t.FK_TeamId = tm.TeamId
                LEFT JOIN DAS_DD_CompetitorProduct cmp ON prod.ProductId = cmp.ProductId
                WHERE P.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ','))
                AND t.FK_TeamId = @TeamId
                AND prs.FiscalYearToDate = (SELECT MAX(FiscalYearToDate) FROM SS_Product_Setup WHERE ProductID = prod.ProductId);
            END
        END
        ELSE IF (@Module = 2)
        BEGIN
            -- Pending DAS At my End
            IF (@Type = 1)
            BEGIN
              	SELECT COUNT(*) AS TotalCount
				FROM DAS_DD_DASProject AS d
				INNER JOIN DAS_DD_Project pro ON  d.ProjectId = pro.ProjectId
				INNER JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
				INNER JOIN SS_Team as team ON pro.TeamId = team.TeamId
				INNER JOIN DAS_DD_DASVendorQuotation v on d.DASId = v.DASId
				WHERE d.ProjectStatusId = @status
            END
            ELSE IF (@Type = 2)
            BEGIN
                -- Pending DAS In my Territory
                SELECT COUNT(DISTINCT das.DASId) AS TotalCount
                FROM DAS_DD_DASProject das
                INNER JOIN DAS_DD_Project pro ON das.ProjectId = pro.ProjectId
                INNER JOIN DAS_DD_DASVendorQuotation v ON das.DASId = v.DASId
                INNER JOIN tblTerritoryMasterNew t ON pro.TerritoryId = t.TerritoryId
                INNER JOIN SS_Team tm ON pro.TeamId = tm.TeamId
                WHERE das.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
                AND pro.TeamId = @TeamId;
            END
            -- Approved DAS
            ELSE IF (@Type = 3)
            BEGIN
                SELECT COUNT(DISTINCT d.DASId) AS TotalCount
                FROM DAS_DD_DASProject AS d
                LEFT JOIN DAS_DD_Project pro ON d.ProjectId = pro.ProjectId
                LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
                LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId
                WHERE team.TeamId = @TeamId
                AND d.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ','));
            END
            -- Reject DAS
            ELSE IF (@Type = 4)
            BEGIN
                SELECT COUNT(DISTINCT d.DASId) AS TotalCount
                FROM DAS_DD_DASProject AS d
                LEFT JOIN DAS_DD_Project pro ON d.ProjectId = pro.ProjectId
                LEFT JOIN tblTerritoryMasterNew AS t ON d.TerritoryId = t.TerritoryId
                LEFT JOIN SS_Team as team ON pro.TeamId = team.TeamId
                WHERE team.TeamId = @TeamId
                AND d.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@ProjectStatusIds, ','));
            END
        END
        ELSE IF (@Module = 3)
        BEGIN
            IF (@Type = 1)
            BEGIN
                -- Pending Consent Form
				SELECT COUNT(*) AS TotalCount
				FROM DAS_DD_DASProject das
				WHERE das.ProjectStatusId = 3
				AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId);
            END
			ELSE IF (@Type = 2)
            BEGIN
                -- Uploaded Consent Form
				SELECT COUNT(DISTINCT das.DASId) AS TotalCount	
				FROM DAS_DD_DASProject das
				INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 0)
				LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
				LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
				LEFT JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
				LEFT JOIN vEmployeeAll em ON trans.EmpId = em.EmpId
				
            END
			ELSE IF (@Type = 3)
            BEGIN
                -- Refused Consent Form
				SELECT COUNT(DISTINCT das.DASId) AS TotalCount	
				FROM DAS_DD_DASProject das
				LEFT JOIN SS_Team t ON das.TeamId = t.TeamId
				INNER JOIN DAS_DD_InsertConsentPolicy  cf ON das.DASId = cf.DAS_ID AND (cf.IsRefused = 1)
				LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
				LEFT JOIN DAS_DD_TransactionLogTAB trans ON cf.Id = trans.Code AND trans.FormId = 3
				LEFT JOIN vEmployeeAll em ON trans.EmpId = em.EmpId

			END
        END    
		ELSE IF (@Module = 4)
        BEGIN
            IF (@Type = 1)
            BEGIN
                -- Get Single POR
				SELECT COUNT(DISTINCT das.DASId) AS TotalCount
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
				AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.DASId);
			END

			ELSE IF (@Type = 2)
            BEGIN
				-- Get Multiple POR					
				SELECT COUNT(DISTINCT das.DASId) AS TotalCount   
				FROM DAS_DD_DASProject das
				LEFT JOIN   SS_TEAM tm ON das.TeamId = tm.TeamId
				LEFT JOIN   tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
				LEFT JOIN   DAS_DD_Project p ON das.ProjectId = p.ProjectId 
				WHERE 
					das.ProjectStatusId = 3 
					AND das.NoofMonths > 1 		
					AND das.NoofMonths > ( SELECT count(*) UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId AND UploadConsent IS NOT NULL)

            END
			ELSE IF (@Type = 3)
            BEGIN
				-- Uploaded POR				
				SELECT COUNT(DISTINCT das.DASId) AS TotalCount
				FROM  DAS_DD_DASProject das
				LEFT JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 0 
				LEFT JOIN SS_TEAM tm ON das.TeamId = tm.TeamId 
				LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
				LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId 
				WHERE das.ProjectStatusId = 3

			END
			
			ELSE IF (@Type = 4)
            BEGIN
				-- Refused POR
				SELECT COUNT(Distinct das.DASId) FROM DAS_DD_DASProject das
				LEFT JOIN DAS_DD_InsertProofOfReceipt por ON das.DASId = por.DAS_ID AND por.IsRefused = 1
				LEFT JOIN SS_TEAM tm ON das.TeamId = tm.TeamId 
				LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId 
				LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId      
				WHERE das.ProjectStatusId = 3				
			END
        END
		
		ELSE IF (@Module = 5)
        BEGIN
            IF (@Type = 1)
            BEGIN
                -- Get Single Underperforming
				SELECT COUNT(DISTINCT pr.ProjectId) AS TotalCount
				FROM DAS_DD_Project pr
				INNER JOIN DAS_DD_ProjProduct pro ON pr.ProjectId = pro.ProjectId
				INNER JOIN DAS_DD_DASProject das ON pr.ProjectId = das.ProjectId
				INNER JOIN SS_TEAM t ON pr.TeamId = t.TeamId
				INNER JOIN tblTerritoryMasterNew ter ON pr.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pr.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID 
				LEFT JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId AND rcm.AddedBy = emp.EmpId
				WHERE
				pr.ProjectId IN (
					SELECT pr.ProjectId
					FROM DAS_DD_Project pr
					INNER JOIN DAS_DD_ProjTeams team ON pr.ProjectId = team.FK_DAS_DD_ProjectId 
					WHERE pr.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
					GROUP BY pr.ProjectId
					HAVING COUNT(team.Fk_TeamId)  = 1
				);
            END
			ELSE IF (@Type = 2)
            BEGIN
				-- Get Multiple Underperforming				
				WITH ProjectDetails AS (
				SELECT 
				p.ProjectId, p.TeamId, t.Name AS TeamName, p.TerritoryId, ter.TerritoryName, p.SPO_Name, p.CustomerCode, p.CustomerName,
				p.CustomerSpeciality, p.CustomerCity, pro.ProductId, pro.Units, pro.Value, das.Honorarium, das.AcademicSpeciality, cm.Id, cm.Comment, cm.AddedBy, emp1.Name, 
				cm.AddedOn, cm.Attachment, rcm.Id AS ReplyCommentId, rcm.Comment AS ReplyComment, rcm.AddedBy AS ReplyCommentEmpId, rcm.AddedOn AS ReplyAddedOn, 
				emp2.Name AS ReplyAddedByName, ROW_NUMBER() OVER (PARTITION BY p.ProjectId ORDER BY p.ProjectId) AS rn
				FROM 
					DAS_DD_Project p
				LEFT JOIN DAS_DD_ProjProduct pro ON p.ProjectId = pro.ProjectId
				LEFT JOIN DAS_DD_DASProject das ON p.ProjectId = das.ProjectId
				LEFT JOIN SS_TEAM t ON p.TeamId = t.TeamId
				LEFT JOIN tblTerritoryMasterNew ter ON p.TerritoryId = ter.TerritoryId
				LEFT JOIN DAS_DD_InsertUnderperformingComment cm ON pro.ProjectId = cm.ProjectId
				LEFT JOIN DAS_DD_InsertReplyComment rcm ON cm.Id = rcm.CommentID
				LEFT JOIN vEmployeeAll emp1 ON cm.AddedBy = emp1.EmpId
				LEFT JOIN vEmployeeAll emp2 ON rcm.AddedBy = emp2.EmpId
				WHERE 
					p.ProjectId IN (
						SELECT pt.FK_DAS_DD_ProjectId
						FROM DAS_DD_ProjTeams pt
						INNER JOIN DAS_DD_Project p ON p.ProjectId = pt.FK_DAS_DD_ProjectId
						WHERE p.ProjectStatusId IN (1, 2, 4, 5, 6, 7)
						GROUP BY pt.FK_DAS_DD_ProjectId
						HAVING COUNT(pt.Fk_TeamId) > 1
					)
			)
			SELECT 
				COUNT(DISTINCT ProjectId) AS TotalCount
			FROM 
				ProjectDetails
            END	
        END	
	END TRY
    BEGIN CATCH
        -- Error handling code
        DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
        SELECT 
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();
        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO