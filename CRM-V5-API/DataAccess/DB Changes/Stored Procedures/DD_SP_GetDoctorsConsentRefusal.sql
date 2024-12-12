IF OBJECT_ID('dbo.DD_SP_GetDoctorsConsentRefusal', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetDoctorsConsentRefusal
END
GO


--added by Safra on 14-May-24
CREATE PROCEDURE DD_SP_GetDoctorsConsentRefusal
@TeamId nvarchar(max) = null
AS
    BEGIN
		 SELECT PM.ProjectId, B.BrickID, B.Brick INTO #BrickData
		 FROM DAS_DD_ProjMedical AS PM
		 LEFT JOIN SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
		 LEFT JOIN SS_Brick AS B ON B.BrickID = R.BrickID

		Select P.DASId,P.DASCode, (select Name from vEmployeeAll Where EmpId = DP.CreatedBy) as CreatedBy, (SELECT TOP(1) DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE code = P.DASId AND Status = 3 ORDER BY DataEntryDateTime DESC) AS ApprovedOn, P.Honorarium, P.CustomerName, P.CustomerSpeciality,   
		STUFF(( SELECT DISTINCT ', ' + B.Brick FROM #BrickData AS B WHERE B.ProjectId = P.ProjectId
		FOR XML PATH(''), TYPE ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Brick,
		P.CustomerCity, C.PersonName +' ('+C.Designation+') ' as ResponsibleIndividualforProofofReceipt,
		C.Refusal ,(select Name from vEmployeeAll Where EmpId = C.AcknowledgedBy) as AcknowledgedBy , C.AcknowledgedOn
		FROM DAS_DD_DASProject AS P 
		LEFT JOIN  DAS_DD_Project AS DP ON DP.ProjectId = P.ProjectId
		LEFT JOIN  DAS_DD_ProjMedical AS PM ON PM.ProjectId = P.ProjectId
		LEFT JOIN  SS_Retailer AS R ON R.RetailerID = PM.MedicalStoreId
		LEFT JOIN DAS_DD_InsertConsentPolicy C ON P.DASId = C.DAS_ID
		 INNER JOIN tblTerritoryMasterNew tmn ON tmn.TerritoryId = P.TerritoryId
		INNER JOIN SS_Team as team ON P.TeamId = team.TeamId
		WHERE C.Refusal IS NOT NULL AND C.Refusal <> '' AND C.AcknowledgedBy IS NULL AND
		 (@TeamId IS NULL OR P.TeamId IN (SELECT TRIM(tuple) FROM DD_Fn_split_string(@TeamId, ',')))
		GROUP BY P.DASId,P.DASCode,P.ProjectId, DP.CreatedBy, P.Honorarium, P.CustomerName, P.CustomerSpeciality,
         P.CustomerCity, C.PersonName, C.Designation, C.Refusal, C.AcknowledgedBy, C.AcknowledgedOn;

		 DROP TABLE #BrickData
    END
GO