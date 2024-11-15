
IF OBJECT_ID('dbo.DD_SP_GETPENDINGMULTIPOR', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GETPENDINGMULTIPOR
END
GO



CREATE PROCEDURE DD_SP_GETPENDINGMULTIPOR
@EmpId int = 0
AS
BEGIN

	-- Create the temporary table
	CREATE TABLE #TempDASProject
	(
		DASId INT,
		DASCode NVARCHAR(255),
		TeamId INT,
		TeamName NVARCHAR(255),
		TerritoryId INT,
		TerritoryName NVARCHAR(255),
		SPO_Name NVARCHAR(255),
		CustomerName NVARCHAR(255),
		CustomerCity NVARCHAR(255),
		Honorarium DECIMAL(18, 2),
		NoofMonths INT,
		ProjectId INT,
		DataEntryDateTime DATETIME,
		Brick NVARCHAR(255)
	);

	-- Insert data into the temporary table
	INSERT INTO #TempDASProject
	(
		DASId,DASCode, TeamId, TeamName, TerritoryId, TerritoryName, SPO_Name, CustomerName, CustomerCity, 
		Honorarium, NoofMonths, ProjectId, DataEntryDateTime, Brick
	)
	SELECT 
		das.DASId, das.DASCode,
		tm.TeamId,
		tm.Name as TeamName, 
		das.TerritoryId, 
		ter.TerritoryName, 
		das.SPO_Name, 
		das.CustomerName, 
		das.CustomerCity, 
		das.Honorarium,  
		das.MonthlyInstallments as NoofMonths, 
		p.ProjectId,
		(SELECT TOP 1 trans.DataEntryDateTime 
			FROM DAS_DD_TransactionLogTAB trans
			WHERE trans.Code = das.DASId 
			ORDER BY trans.DataEntryDateTime DESC) AS DataEntryDateTime,
		(SELECT TOP 1 B.Brick
			FROM DAS_DD_ProjMedical AS PM
			LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
			LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID     
			WHERE PM.ProjectId = p.ProjectId ) AS Brick 
	FROM 
		DAS_DD_DASProject das
	LEFT JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId 
	LEFT JOIN SS_TEAM tm ON ISNULL(das.TeamId , p.TeamId) = tm.TeamId
	LEFT JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId
	WHERE 
		das.ProjectStatusId = 3 
		AND das.MonthlyInstallments > 1 		
		AND (das.MonthlyInstallments > (SELECT COUNT(*) FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId  AND EmpId Is Null) 
			OR NOT EXISTS (SELECT DASId FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = das.dasId  AND EmpId Is Null))
	ORDER BY das.DASId DESC;

	WITH TopDelegateRecord AS (
		SELECT 
        * ,
        ROW_NUMBER() OVER (PARTITION BY Das_Id ORDER BY Id DESC) AS rn
    FROM 
        DAS_DD_InsertProofOfReceipt
    WHERE 
        EmpId IS NOT NULL
		
	)

	-- Query the temporary table to verify the data
	SELECT tempdas.*   FROM #TempDASProject as tempdas
	LEFT JOIN TopDelegateRecord as POR On tempdas.DASId = POR.DAS_ID
	Where (POR.EmpId = @EmpId OR POR.EmpId IS NULL) AND (Por.rn = 1 OR POR.rn Is Null)

	-- Drop the temporary table when done
	 DROP TABLE #TempDASProject;



END
GO
