-- added by : Muhammad Areeb on 13 Aug 2024

IF OBJECT_ID('dbo.DAS_DD_ProjectEditXMLSP', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DAS_DD_ProjectEditXMLSP
END
GO


CREATE PROCEDURE [dbo].[DAS_DD_ProjectEditXMLSP]
	 @XmlProjectData XML = NULL
	,@XmlProductData XML = NULL
	,@XmlProductDetailData XML = NULL
	,@xmlProjectId Varchar(50)

AS

BEGIN
BEGIN TRANSACTION [Tran1]
BEGIN TRY
	
DECLARE @hDoc1 INT
DECLARE @hDoc2 INT
DECLARE @hDoc3 INT
 

		--DECLARE THE VARIABLES FOR HOLDING DATA.	
		EXEC sp_xml_preparedocument @hDoc1 OUTPUT,@XmlProjectData
		EXEC sp_xml_preparedocument @hDoc2 OUTPUT,@XmlProductData
		EXEC sp_xml_preparedocument @hDoc3 OUTPUT,@XmlProductDetailData

		UPDATE DAS_DD_Project
		SET SPO_Name = i.SPO_Name
		,TerritoryId = i.TerritoryId
		FROM (
		SELECT 
			 SPO_Name
			,TerritoryId
		FROM OPENXML(@hDoc1, '/Insert1/DAS_DD_Project') WITH DAS_DD_Project
		) i
		WHERE DAS_DD_Project.ProjectId = @xmlProjectId

		PRINT 'DD_SP_UpdateProject Update successfully'
				


		Delete DAS_DD_ProjProduct WHERE ProjectId = @xmlProjectId
		
		Insert INTO DAS_DD_ProjProduct(
				 ProjectId
				,ProductId
				,Units
				,Value
			)
		SELECT 
			ProjectId
			,ProductId
			,Units
			,Value
		FROM OPENXML(@hDoc2, '/Insert1/DAS_DD_ProjProduct') WITH DAS_DD_ProjProduct

		PRINT 'DAS_DD_ProjProduct successfully'

		Delete DAS_DD_CompetitorProduct WHERE ProjectId = @xmlProjectId

		Insert INTO DAS_DD_CompetitorProduct(
				ProductId
				,ProductName
				,Units
				,projectId
			)
		SELECT
			 ProductId
			,ProductName
			,Units
			,projectId
		FROM OPENXML(@hDoc3, '/Insert1/DAS_DD_CompetitorProduct') WITH DAS_DD_CompetitorProduct

		EXEC sp_xml_removedocument @hDoc1
		EXEC sp_xml_removedocument @hDoc2
		EXEC sp_xml_removedocument @hDoc3
				
	COMMIT TRANSACTION [Tran1]
END TRY
BEGIN CATCH
	ROLLBACK TRANSACTION [Tran1]
END CATCH
END

GO


