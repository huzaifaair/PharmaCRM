IF OBJECT_ID('dbo.DD_SP_InsertProject', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertProject
END
GO
--added by : Muhammad Shoaib on 25 April 2024

CREATE PROCEDURE DD_SP_InsertProject
(  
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
    @ProjectId INT OUTPUT 
)
AS
BEGIN
    SET NOCOUNT ON;
	
	INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, LastClosingMonth, 
	TrackingRequest, ProjectDuration, ProjectStatusId, CreatedBy, RequestCreatedOn,UserRole,TeamId,CreatedOn)
    VALUES (@TerritoryId, @SPO_Name, @CustomerName, @CustomerCode, @CustomerSpeciality, @CustomerCity, @LastClosingMonth, 
	@TrackingRequest, @ProjectDuration, @ProjectStatusId, @CreatedBy, @RequestCreatedOn,@UserRole,@TeamId,  @RequestCreatedOn);
	
	SET @ProjectId = SCOPE_IDENTITY();

END;

GO