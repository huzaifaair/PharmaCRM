IF OBJECT_ID('dbo.DD_SP_GetDASProjectDetails', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDASProjectDetails
END
GO

--added by : Muhammad Shoaib On 14 May 2024


CREATE PROCEDURE DD_SP_GetDASProjectDetails 
@EmpId int = 0, 
@TeamId int = 0
AS
BEGIN
    SET NOCOUNT ON;

	CREATE TABLE #TempDASProject
		(
			DASId INT,
			DASCode NVARCHAR(255),
			SPO_Name NVARCHAR(255),
			CustomerName  NVARCHAR(255),
			CustomerCity NVARCHAR(255),
			TeamId INT ,
			TeamName NVARCHAR(255),
			TerritoryId INT,
			TerritoryName NVARCHAR(255),
			Honorarium DECIMAL(18, 2),
			TitleofAccount NVARCHAR(MAX),
			Beneficiary INT,
			DataEntryDateTime DATETIME,
			PaymentMode INT
		);

		INSERT INTO #TempDASProject
		(
			DASId, DASCode, SPO_Name , CustomerName,  CustomerCity, TerritoryId, TeamId, TeamName,  TerritoryName, Honorarium,
			 DataEntryDateTime, TitleofAccount , Beneficiary , PaymentMode
		)
		SELECT 
			das.DASId,das.DASCode , das.SPO_Name, das.CustomerName,
			das.CustomerCity,    das.TerritoryId,    t.TeamId,
			t.Name AS TeamName,    tr.TerritoryName,     das.Honorarium, 
			MAX(trans.DataEntryDateTime) AS DataEntryDateTime,     das.TitleofAccount,    das.Beneficiary,    das.PaymentMode
		FROM DAS_DD_DASProject das
		LEFT JOIN DAS_DD_Project Proj ON das.ProjectId = Proj.ProjectId
		LEFT JOIN SS_Team t ON ISNULL(das.TeamId , Proj.TeamId) = t.TeamId
		LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId
		LEFT JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code And trans.Status = 3 aNd (trans.FormId = 6 Or trans.FormId = 1)
		LEFT JOIN vEmployeeAll em ON trans.EmpId = em.EmpId
		WHERE das.ProjectStatusId = 3  AND das.TeamId = @TeamId
			AND NOT EXISTS (SELECT 1 FROM DAS_DD_InsertConsentPolicy WHERE DAS_ID = das.DASId AND EmpId Is Null)
		GROUP BY 
			das.DASId, das.DASCode, das.SPO_Name, das.CustomerName, das.CustomerCity, das.TerritoryId, t.TeamId, t.Name, tr.TerritoryName, das.Honorarium, das.TitleofAccount, das.Beneficiary,das.PaymentMode
		ORDER BY 
			das.DASId ASC;


		WITH TopDelegateRecord AS (
			SELECT 
			* ,
			ROW_NUMBER() OVER (PARTITION BY Das_Id ORDER BY Id DESC) AS rn
		FROM 
			DAS_DD_InsertConsentPolicy
		WHERE 
			EmpId IS NOT NULL
		)

			SELECT tempdas.*   FROM #TempDASProject as tempdas
			LEFT JOIN TopDelegateRecord as Consent On tempdas.DASId = Consent.DAS_ID
			Where (Consent.EmpId = @EmpId OR Consent.EmpId IS NULL) AND (Consent.rn = 1 OR Consent.rn Is Null)




			Drop Table #TempDASProject
END
GO

