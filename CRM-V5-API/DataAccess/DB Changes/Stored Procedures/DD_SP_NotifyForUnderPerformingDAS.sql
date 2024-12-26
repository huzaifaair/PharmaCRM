 IF OBJECT_ID('dbo.DD_SP_NotifyForUnderPerformingDAS', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_NotifyForUnderPerformingDAS
END
GO

CREATE PROCEDURE DD_SP_NotifyForUnderPerformingDAS
AS
BEGIN 

CREATE TABLE #TABLE01 (
    ProjectId INT,
    ProjectName NVARCHAR(255),
    DASId INT,
    TeamId INT,
    TeamName NVARCHAR(255),
    TerritoryId INT,
    TerritoryName NVARCHAR(255),
    SPO_Name NVARCHAR(255),
    CustomerCode NVARCHAR(50),
    CustomerName NVARCHAR(255),
    CustomerSpeciality NVARCHAR(255),
    CustomerCity NVARCHAR(255),
    ProductId NVARCHAR(50),
    Units INT,
    Value DECIMAL(18, 2),
    Honorarium DECIMAL(18, 2),
    AcademicSpeciality NVARCHAR(255),
    RequestCreatedOn DATETIME,
    CommentId INT,
    Comment NVARCHAR(MAX),
    AddedBy INT,
    AddedByName NVARCHAR(255),
    CommentAddedOn DATETIME,
    Attachment NVARCHAR(MAX),
    ReplyId INT,
    ReplyComment NVARCHAR(MAX),
    ReplyAddedBy INT,
    ReplyAddedOn DATETIME,
    ReplyAddedByName NVARCHAR(255),
    NoofMonths INT,
    TrackingRequest NVARCHAR(255),
    FromDate DATETIME,
    ToDate DATETIME,
    RowCounts INT,
	SalesAchieved INT,
	DurationPercentage INT,
	SalesTargetPercentage INT
);
 CREATE TABLE #TABLE02 (
    ProjectId INT,
    ProjectName NVARCHAR(255),
    DASId INT,
    TeamId NVARCHAR(255),
    TeamName NVARCHAR(255),
    TerritoryId INT,
    TerritoryName NVARCHAR(255),
    SPO_Name NVARCHAR(255),
    CustomerCode NVARCHAR(50),
    CustomerName NVARCHAR(255),
    CustomerSpeciality NVARCHAR(255),
    CustomerCity NVARCHAR(255),
    ProductId NVARCHAR(50),
    Units INT,
    Value DECIMAL(18, 2),
    Honorarium DECIMAL(18, 2),
    AcademicSpeciality NVARCHAR(255),
    RequestCreatedOn DATETIME,
    CommentId INT,
    Comment NVARCHAR(MAX),
    AddedBy INT,
    AddedByName NVARCHAR(255),
    CommentAddedOn DATETIME,
    Attachment NVARCHAR(MAX),
    ReplyId INT,
    ReplyComment NVARCHAR(MAX),
    ReplyAddedBy INT,
    ReplyAddedOn DATETIME,
    ReplyAddedByName NVARCHAR(255),
    NoofMonths INT,
    TrackingRequest NVARCHAR(255),
    FromDate DATETIME,
    ToDate DATETIME,
    RowCounts INT,
	SalesAchieved INT,
	DurationPercentage INT,
	SalesTargetPercentage INT
);

CREATE TABLE #ResponseTable(
DASID INT,
CustomerName  NVARCHAR(MAX),
TerritoryName NVARCHAR(MAX)
)

DECLARE @DATE1 INT = JSON_VALUE((SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 7), '$.Date1');
DECLARE @DATE2 INT = JSON_VALUE((SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 7), '$.Date2');

DECLARE @Today INT = DAY(GETDATE()); -- Extract only the day part of today's date

IF @Today = @DATE1 OR @Today = @DATE2
BEGIN
   INSERT INTO #TABLE01
	EXEC DD_SP_GETSINGLEUNDERPERFORMING NULL,NULL

	INSERT INTO #TABLE02
	EXEC DD_SP_GETMULTIUNDERPERFORMING NULL,NULL
  
	INSERT INTO #ResponseTable
	SELECT  DASId,CustomerName, TerritoryName FROM #TABLE01
	UNION ALL
	SELECT DASId,CustomerName, TerritoryName FROM #TABLE02 

	Select * from #ResponseTable Group by DASID,TerritoryName, CustomerName
END
ELSE
BEGIN
  
    PRINT 'Today does not match Date1 or Date2. No action taken.';
END


DROP TABLE #TABLE01
DROP TABLE #TABLE02
DROP TABLE #ResponseTable;

END
GO