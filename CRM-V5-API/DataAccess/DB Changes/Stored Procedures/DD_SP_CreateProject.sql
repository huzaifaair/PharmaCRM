IF OBJECT_ID('dbo.DD_SP_CreateProject', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_CreateProject
END
GO 

CREATE PROCEDURE DD_SP_CreateProject
(  
    @ProjectName NVARCHAR(MAX),
    @TerritoryId NVARCHAR(50),
    @SPO_Name NVARCHAR(100),
    @CustomerName NVARCHAR(100),
    @CustomerCode NVARCHAR(50),
    @CustomerSpeciality NVARCHAR(100),
    @CustomerCity NVARCHAR(100),
    @LastClosingMonth DATETIME,
    @TrackingRequest NVARCHAR(100),
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @CreatedBy INT,
    @RequestCreatedOn DATETIME,	
	@UserRole VARCHAR(50),
	@TeamId INT,
	@MedicalStores NVARCHAR(MAX) = NULL,
	@ProjectProducts NVARCHAR(MAX) = NULL,
	@Teams NVARCHAR(MAX) = NULL,
    @ProjectId INT OUTPUT 
)
AS
BEGIN

	BEGIN TRY
		BEGIN TRANSACTION aa

		CREATE TABLE #TempMedicalStores (
			 ProjectId INT ,
			 MedicalStoreId NVARCHAR(50),
			 SalesShare DECIMAL(18,2),
			 CityId NVARCHAR(50),
			 Brick NVARCHAR(50)
		);
		CREATE TABLE #TempProductData (
			ProjectId INT,                   
			ProductId NVARCHAR(50),     
			ExpectedSalesUnits DECIMAL(18, 2),        
			ExpectedSalesValue DECIMAL(18, 2)  
		);
		CREATE TABLE #TempCompetitorProducts (
			ProductId NVARCHAR(255),                  
			ProductName NVARCHAR(255),     
			Units INT,                   
			ProjectId INT                  
		);
		CREATE TABLE #TempTeamProjects (
			FK_TeamId NVARCHAR(50),               
			FK_DAS_DD_ProjectId INT,     
			EmployeeId NVARCHAR(50)                 
		);

		PRINT 'Adding Project started'
	
		SET NOCOUNT ON;
		INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, LastClosingMonth, 
		TrackingRequest, ProjectDuration, ProjectStatusId, CreatedBy, RequestCreatedOn,UserRole,TeamId,CreatedOn,ProjectName)
		VALUES (@TerritoryId, @SPO_Name, @CustomerName, @CustomerCode, @CustomerSpeciality, @CustomerCity, @LastClosingMonth, 
		@TrackingRequest, @ProjectDuration, @ProjectStatusId, @CreatedBy, @RequestCreatedOn,@UserRole,@TeamId,  @RequestCreatedOn,@ProjectName);
	
		SET @ProjectId = SCOPE_IDENTITY();
		PRINT '@ProjectId ' + CAST(@ProjectId as VARCHAR)
		PRINT 'Adding Project eneded'
	
		PRINT '+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++'
		IF @MedicalStores IS NOT NULL
		BEGIN
			PRINT 'Adding Medical Store Started'
		
			INSERT INTO #TempMedicalStores (ProjectId, MedicalStoreId, SalesShare, CityId, Brick )
			SELECT @ProjectId, T.c.value('(MedicalStoreId)[1]', 'NVARCHAR(50)') AS MedicalStoreId, T.c.value('(SalesShare)[1]', 'DECIMAL(18,2)') AS SalesShare,
			T.c.value('(CityId)[1]', 'NVARCHAR(50)') AS CityId, T.c.value('(Brick)[1]', 'NVARCHAR(50)') AS Brick
			FROM (SELECT CAST(@MedicalStores AS XML) AS XMLData) AS A
			CROSS APPLY A.XMLData.nodes('/ArrayOfProjectMedicalStore/ProjectMedicalStore') AS T(c);

			INSERT INTO DAS_DD_ProjMedical (ProjectId, MedicalStoreId, SalesShare, CityId, Brick)
			Select * from #TempMedicalStores

			DROP TABLE #TempMedicalStores;
			PRINT 'Adding Medical Store ended'
		END
		IF @Teams IS NOT NULL
		BEGIN
			PRINT 'Adding Teams Started'
		
			DECLARE @xml XML = CAST(@Teams AS XML);
			INSERT INTO #TempTeamProjects (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
			SELECT T.value('(TeamId)[1]', 'INT') AS TeamId,@ProjectId, T.value('(FellowApproverId)[1]', 'INT') AS FellowApproverId
			FROM @xml.nodes('/ArrayOfProjectTeam/ProjectTeam') AS X(T);
			
			INSERT INTO DAS_DD_ProjTeams (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
			Select * from #TempTeamProjects

			DROP TABLE #TempTeamProjects
			PRINT 'Adding Teams ended'
		END
		IF @ProjectProducts IS NOT NULL
		BEGIN
			PRINT 'Adding Project Products Started'
		
			DECLARE @ProjectProductxml XML = CAST(@ProjectProducts AS XML);
			INSERT INTO #TempProductData
			SELECT @ProjectId as ProjectId, P.value('(ProductId)[1]', 'NVARCHAR(50)') AS ProductId, P.value('(ExpectedSalesUnits)[1]', 'DECIMAL(18,2)') AS Units,
			P.value('(ExpectedSalesValue)[1]', 'DECIMAL(18,2)') AS Value
			FROM @ProjectProductxml.nodes('/ArrayOfProjProd/ProjProd') AS P(P)

			INSERT INTO DAS_DD_ProjProduct (ProjectId, ProductId, Units, Value)
			SELECT * FROM #TempProductData;

			INSERT INTO #TempCompetitorProducts
			SELECT P.value('(ProductId)[1]', 'NVARCHAR(50)') AS ProductId, C.value('(Name)[1]', 'NVARCHAR(100)') AS ProductName, C.value('(Units)[1]', 'INT') AS Units, @ProjectId AS ProjectId
			FROM @ProjectProductxml.nodes('/ArrayOfProjProd/ProjProd') AS P(P)
			CROSS APPLY P.nodes('ProductUnitList/CompetitorListForEdit') AS C(C);

			INSERT INTO DAS_DD_CompetitorProduct (ProductId, ProductName, Units, projectId)
			SELECT * FROM #TempCompetitorProducts

			DROP TABLE #TempProductData
			DROP TABLE #TempCompetitorProducts
			PRINT 'Adding Project Products ended'
		END
		COMMIT TRANSACTION aa;
	END TRY
	BEGIN CATCH
		-- Check if there is an active transaction to rollback
		IF XACT_STATE() <> 0
		BEGIN
			ROLLBACK TRANSACTION aa;
		END
	END CATCH;
END;

GO