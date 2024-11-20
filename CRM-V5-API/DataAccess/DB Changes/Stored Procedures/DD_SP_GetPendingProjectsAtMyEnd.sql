IF OBJECT_ID('dbo.DD_SP_GetPendingProjectsAtMyEnd', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
END
GO

CREATE PROCEDURE dbo.DD_SP_GetPendingProjectsAtMyEnd
	@projectStatusId INT 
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

		Where Proj.ProjectStatusId = @projectStatusId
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
		
		--WITH ProjectData AS (
		--SELECT 
		--	P.ProjectId, Prt.DAS_DD_ProjTeams, Pr.ProductID, cp.ProductId AS CP_ID, cp.ProductName AS CP_NAME, cp.Units AS CP_Units, 
		--	tr.TerritoryId, tr.TerritoryName, P.SPO_Name, P.RequestCreatedOn, P.CustomerName, P.CustomerSpeciality, P.CustomerCity, 
		--	SS_Product_Setup.Product, Pr.Units AS Pr_Units, Pr.Value, st.Name, med.SalesShare AS SaleShare,
		--	ROW_NUMBER() OVER (PARTITION BY P.ProjectId ORDER BY SS_Product_Setup.FiscalYearToDate DESC) AS row_num
		--	FROM DAS_DD_Project AS P
		--	LEFT JOIN DAS_DD_ProjProduct Pr ON P.ProjectId = Pr.ProjectId
		--	LEFT JOIN DAS_DD_ProjTeams Prt ON P.ProjectId = Prt.FK_DAS_DD_ProjectId
		--	LEFT JOIN DAS_DD_CompetitorProduct cp ON cp.projectId = p.ProjectId
		--	LEFT JOIN tblTerritoryMasterNew tr ON P.TerritoryId = tr.TerritoryId
		--	LEFT JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId
		--	LEFT JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId 
		--	LEFT JOIN SS_Team St ON t.FK_TeamId = St.TeamId
		--	lEFT JOIN DAS_DD_ProjMedical med ON med.ProjectId = p.ProjectId 
		--	WHERE P.ProjectStatusId = 2
		--	AND SS_Product_Setup.FiscalYearToDate = (
		--		SELECT MAX(FiscalYearToDate) 
		--		FROM SS_Product_Setup 
		--		WHERE SS_Product_Setup.ProductID = Pr.ProductId
		--	)
		--)
		--SELECT 
		--ProjectId, DAS_DD_ProjTeams, ProductID, CP_ID, CP_NAME, CP_Units, TerritoryId, TerritoryName, SPO_Name, RequestCreatedOn, CustomerName, CustomerSpeciality, 
		--CustomerCity, Product, Pr_Units, Value, Name, SaleShare
		--FROM ProjectData
		--WHERE row_num = 1
		--ORDER BY 
		--ProjectId DESC;
	END;
GO
