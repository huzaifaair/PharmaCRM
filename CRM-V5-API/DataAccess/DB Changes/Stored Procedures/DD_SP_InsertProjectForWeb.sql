IF OBJECT_ID('dbo.DD_SP_InsertProjectForWeb', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_InsertProjectForWeb
END
GO

CREATE PROCEDURE DD_SP_InsertProjectForWeb
    @ProjectName NVARCHAR(MAX),
    @TerritoryId VARCHAR(50),
    @SPO_Name VARCHAR(100),  
    @DoctorCode VARCHAR(50),
    @Name VARCHAR(100),
    @Speciality VARCHAR(100),
    @City VARCHAR(200),
    @ProjectDuration INT,
    @ProjectStatusId INT,
    @CreatedBy VARCHAR(50),
    @CreatedOn DATETIME = NULL,
    @LastClosingMonth DATETIME = NULL,
    @TrackingRequest VARCHAR(50) = NULL,
    @RequestCreatedOn DATETIME,
    @TeamId INT,
    @TeamName VARCHAR(50),
	@UserRole VARCHAR(50),
    @ProjectId INT OUTPUT -- Added output parameter for ProjectId
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerCode, CustomerName, CustomerSpeciality, CustomerCity, ProjectDuration, ProjectStatusId, CreatedBy,CreatedOn, LastClosingMonth, TrackingRequest, RequestCreatedOn, TeamId, TeamName,UserRole,ProjectName)
    VALUES (@TerritoryId, @SPO_Name, @DoctorCode, @Name, @Speciality, @City, @ProjectDuration, @ProjectStatusId, @CreatedBy,@CreatedOn, @LastClosingMonth, @TrackingRequest, @RequestCreatedOn, @TeamId, @TeamName,@UserRole,@ProjectName);

    SET @ProjectId = SCOPE_IDENTITY(); -- Assign the newly inserted ProjectId to the output parameter
END;
GO