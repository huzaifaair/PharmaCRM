IF OBJECT_ID('dbo.DD_SP_GetPendingProjectsAtMyEnd', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
END
GO

CREATE PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
	@projectStatusId VARCHAR(MAX) = NULL ,
	@TeamId INT = NULL
AS
	BEGIN
	
		
		Select 
			Proj.ProjectId ,Proj.ProjectName, tr.TerritoryId , tr.TerritoryName , 
			Proj.SPO_Name , Doc.Code as CustomerCode , Doc.Name  as CustomerName	 , Doc.DoctorId  as CustomerId, Loc.Address as Address ,
			city.City , Speciality.Name as SpecialiityName ,  Proj.LastClosingMonth , Proj.TrackingRequest , Proj.ProjectDuration , Proj.ProjectStatusId
			,Proj.RequestCreatedOn , Proj.CreatedBy ,	Proj.UserRole , Proj.TeamId , team.Name
		INTO #DASPendingProjectAtMyEnd
		From DAS_DD_Project AS Proj
		LEFT JOIN tblTerritoryMasterNew tr ON Proj.TerritoryId = tr.TerritoryId
		LEFT JOIN SS_Team team ON Proj.TeamId = team.TeamId
		INNER JOIN DAS_Doctor Doc ON Proj.CustomerCode = Doc.Code
		INNER JOIN Speciality Speciality ON Doc.SId = Speciality.SId
		INNER JOIN DAS_DoctorLocation Loc ON Doc.DoctorId = Loc.DoctorId
		INNER JOIN SS_City city ON Loc.CityId = city.CityID

		Where Proj.ProjectStatusId IN (SELECT tuple FROM DD_Fn_split_string(@projectStatusId, ',')) AND (@TeamId IS NULL OR Proj.TeamId = @TeamId)
		AND (
        (
            -- Include projects where DAS is created
            EXISTS (
                SELECT 1
                FROM DAS_DD_DASProject DAS
                WHERE DAS.ProjectId = Proj.ProjectId
                  AND DAS.ProjectStatusId = Proj.ProjectStatusId
            )
        )
        OR 
        (
            -- Include projects where DAS is NOT created, but status is not 2(pending at sm)
            NOT EXISTS (
                SELECT 1
                FROM DAS_DD_DASProject DAS
                WHERE DAS.ProjectId = Proj.ProjectId
            )
            AND Proj.ProjectStatusId <> 2 -- Exclude if status is 2 and no DAS created
        ))
		Order By Proj.ProjectId desc

		Select * from #DASPendingProjectAtMyEnd
		Select ProjectId , CityId , Brick , MedicalStoreId , SalesShare  from DAS_DD_ProjMedical
		Where ProjectId IN(Select ProjectId from #DASPendingProjectAtMyEnd)

		Select ProjectId ,  ddProd.ProductId , prod.Product , SalesLastSixMonthsValue , Units as ExpectedSalesUnits , Value as ExpectedSalesValue From DAS_DD_ProjProduct as ddProd
		LEFT OUTER JOIN SS_Product_Setup prod ON ddProd.ProductId = prod.ProductID
		Where prod.FiscalYearToDate = (Select MAX(FiscalYearToDate) From SS_Product_Setup Where ProductId = ddProd.ProductId)
		AND ProjectId IN(Select ProjectId from #DASPendingProjectAtMyEnd)

		Select ProductId , ProductName as Name, Units , projectId  From DAS_DD_CompetitorProduct
		Where ProductId <> '' AND ProjectId IN(Select ProjectId from #DASPendingProjectAtMyEnd)


		Select FK_DAS_DD_ProjectId as ProjectId , FK_TeamId as TeamId , 
				EmployeeId as FellowApproverId , team.Name as TeamName
		From DAS_DD_ProjTeams ProjTeam
		INNER JOIN SS_Team team On team.TeamId = ProjTeam.FK_TeamId 
		Where FK_DAS_DD_ProjectId IN (Select ProjectId from #DASPendingProjectAtMyEnd)
	END;
GO
