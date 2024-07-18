IF OBJECT_ID('dbo.DD_SP_CronJob_CheckAndSkipRequest', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_CronJob_CheckAndSkipRequest
END
GO
USE [PharmaCRM]
GO

/****** Object:  StoredProcedure [dbo].[DD_SP_CronJob_CheckAndSkipRequest]    Script Date: 18-Jul-24 11:45:32 AM ******/
DROP PROCEDURE [dbo].[DD_SP_CronJob_CheckAndSkipRequest]
GO

/****** Object:  StoredProcedure [dbo].[DD_SP_CronJob_CheckAndSkipRequest]    Script Date: 18-Jul-24 11:45:32 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DD_SP_CronJob_CheckAndSkipRequest]
AS
BEGIN 
    PRINT 'Start : DD_SP_CronJob_CheckAndSkipRequest'

    -- Declare Variables
    DECLARE @json NVARCHAR(MAX);
    DECLARE @startIndex INT;
    DECLARE @endIndex INT;
    DECLARE @roleArray NVARCHAR(MAX);
    DECLARE @pos__Escalation INT = 1;
    DECLARE @endPos_Escalation INT;
    DECLARE @pair_Escalation NVARCHAR(MAX);
    DECLARE @key_Escalation NVARCHAR(MAX);
    DECLARE @value_Escalation NVARCHAR(MAX);
    DECLARE @ID INT;
    DECLARE @CreatedTime DATETIME;
    DECLARE @LastUpdatedTime DATETIME;
    DECLARE @EscalationKey VARCHAR(15);
    DECLARE @EscalationValue INT;
    DECLARE @SkippedProjects TABLE (Id INT);

    -- Creating temp tables to store data
    CREATE TABLE #TempRoleData (
        Role NVARCHAR(50),
        RoleVal NVARCHAR(50)
    );

    CREATE TABLE #EscalationPolicy (  
        Key_ VARCHAR(MAX) NULL,  
        Value_ VARCHAR(MAX) NULL		
    );

    CREATE TABLE #CombinedPolicyDetail(  
        AuthKey VARCHAR(MAX) NULL,  
        AuthValue VARCHAR(MAX) NULL,
        EscalationKey VARCHAR(MAX) NULL,  
        EscalationValue VARCHAR(MAX) NULL	
    );  

    CREATE TABLE #DataSummary(  
        Id INT,
        CreatedTime DATETIME NULL,  
        UserRole VARCHAR(15) NULL,
        TeamId INT NULL,
        Status_ VARCHAR(15) NULL,			 
        LastUpdatedTime DATETIME NULL,
        IsProcessed BIT DEFAULT 0
    );  

    -- Query to get DAS and save into temp table
    INSERT INTO #DataSummary (Id, CreatedTime, UserRole, TeamId, Status_, LastUpdatedTime)
    SELECT 
        pro.DASId, 
        pro.CreatedOn, 
        pro.UserRole, 
        pro.TeamId, 
        status.Status,
        (SELECT TOP 1 DataEntryDateTime FROM DAS_DD_TransactionLogTAB WHERE Code = pro.ProjectId) AS LastUpdatedTime
		FROM DAS_DD_DASProject pro
		JOIN DAS_DD_ProjectStatus status ON pro.ProjectStatusId = status.Id
		JOIN DAS_DD_TransactionLogTAB logs ON pro.ProjectId = logs.Code;

    PRINT 'DATA SAVED INTO #DataSummary: Successfully'

    -- Fetch Approval Authority Policy
    PRINT 'Start : Fetching Approval Authority Policy'
    SELECT @json = Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 9;

    -- Remove whitespace and line breaks from JSON to avoid issues with parsing
    SET @json = REPLACE(REPLACE(REPLACE(@json, CHAR(13), ''), CHAR(10), ''), ' ', '');

    -- Find the starting index of the Role array
    SET @startIndex = CHARINDEX('"Role":[{', @json) + LEN('"Role":[');

    -- Find the ending index of the Role array
    SET @endIndex = CHARINDEX(']', @json, @startIndex);

    -- Get the substring containing the Role array
    SET @roleArray = SUBSTRING(@json, @startIndex, @endIndex - @startIndex + 1);

    -- Loop through each object in the Role array and insert into the temporary table
    WHILE CHARINDEX('{', @roleArray) > 0
    BEGIN
        DECLARE @objectEndIndex INT = CHARINDEX('}', @roleArray);
        DECLARE @object NVARCHAR(MAX) = SUBSTRING(@roleArray, 1, @objectEndIndex);

        -- Extract Role and RoleVal from the object
        DECLARE @role NVARCHAR(50) = LTRIM(RTRIM(SUBSTRING(@object, CHARINDEX('"Role":"', @object) + LEN('"Role":"'), CHARINDEX('","RoleVal"', @object) - CHARINDEX('"Role":"', @object) - LEN('"Role":"'))));
        DECLARE @roleVal BIT = CASE WHEN CHARINDEX('"RoleVal":true', @object) > 0 THEN 1 ELSE 0 END;

        -- Insert into temporary table
        INSERT INTO #TempRoleData (Role, RoleVal) VALUES (@role, @roleVal);

        PRINT 'End : successfully data save into #TempRoleData table'
        -- Remove processed object from the roleArray
        SET @roleArray = SUBSTRING(@roleArray, @objectEndIndex + 1, LEN(@roleArray) - @objectEndIndex);
    END;

    PRINT 'Start : Fetching Escalation Policy '

    -- Fetch the JSON settings from the table for PolicyId = 2
    DECLARE @json_Escalation NVARCHAR(MAX);
    SELECT @json_Escalation = settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = 2;

    -- Remove any trailing curly braces
    SET @json_Escalation = REPLACE(REPLACE(@json_Escalation, '}', ''), '{', '');
    SET @json_Escalation = REPLACE(REPLACE(@json_Escalation, ']', ''), '[', '');
    SET @json_Escalation = REPLACE(REPLACE(@json_Escalation, '"', ''), '"', '');

    WHILE @pos__Escalation <= LEN(@json_Escalation)
    BEGIN
        SET @endPos_Escalation = CHARINDEX(',', @json_Escalation, @pos__Escalation);
        IF @endPos_Escalation = 0 SET @endPos_Escalation = LEN(@json_Escalation) + 1;

        SET @pair_Escalation = SUBSTRING(@json_Escalation, @pos__Escalation, @endPos_Escalation - @pos__Escalation);
        SET @pair_Escalation = LTRIM(RTRIM(@pair_Escalation));

        -- Split the pair by colon to get key and value
        DECLARE @colonPos_Escalation INT = CHARINDEX(':', @pair_Escalation);
        SET @key_Escalation = LTRIM(RTRIM(SUBSTRING(@pair_Escalation, 1, @colonPos_Escalation - 1)));
        SET @value_Escalation = LTRIM(RTRIM(SUBSTRING(@pair_Escalation, @colonPos_Escalation + 1, LEN(@pair_Escalation) - @colonPos_Escalation)));

        -- Insert key-value pair into the table
        INSERT INTO #EscalationPolicy(Key_, Value_) VALUES (@key_Escalation, @value_Escalation);

        SET @pos__Escalation = @endPos_Escalation + 1;
        PRINT 'End : successfully data save into #EscalationPolicy table'
    END;
    SELECT * FROM #EscalationPolicy;

    PRINT 'Save both policies into #CombinedPolicyDetail table'
    INSERT INTO #CombinedPolicyDetail
    SELECT 
        Role AS AuthKey, 
        RoleVal AS AuthValue, 
        NULL AS EscalationKey, 
        NULL AS EscalationValue
    FROM 
        #TempRoleData
    UNION ALL
    SELECT 
        NULL AS AuthKey, 
        NULL AS AuthValue, 
        Key_ AS EscalationKey, 
        Value_ AS EscalationValue
    FROM 
        #EscalationPolicy;

    SELECT * FROM #CombinedPolicyDetail;
	
    PRINT 'Start : running the loop for DAS '
    WHILE EXISTS (SELECT * FROM #DataSummary WHERE IsProcessed = 0)
    BEGIN
        -- Select the next row to process
        SELECT TOP 1 @ID = Id, @CreatedTime= CreatedTime, @LastUpdatedTime = LastUpdatedTime 
        FROM #DataSummary WHERE IsProcessed = 0 ORDER BY ID;

        -- Check and skip projects based on conditions
        IF EXISTS (
            SELECT 1
            FROM #CombinedPolicyDetail
            WHERE AuthKey = 'DSM' AND AuthValue = 1 AND EscalationKey = 'DSM' AND DATEDIFF(HOUR, @CreatedTime, GETDATE()) >= EscalationValue
        )
        BEGIN
            PRINT 'Skipping project where pending with DSM exceeds hours.';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
        ELSE IF EXISTS (
            SELECT 1
            FROM #CombinedPolicyDetail
            WHERE AuthKey = 'SM' AND AuthValue = 1 AND EscalationKey = 'SM' AND DATEDIFF(HOUR, @LastUpdatedTime, GETDATE()) >= EscalationValue
        )
        BEGIN
            PRINT 'Skipping project where pending with SM exceeds hours.';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
        ELSE IF EXISTS (
            SELECT 1
            FROM #CombinedPolicyDetail
            WHERE AuthKey = 'PM' AND AuthValue = 1 AND EscalationKey = 'PM' AND DATEDIFF(HOUR, @LastUpdatedTime, GETDATE()) >= EscalationValue
        )
        BEGIN
            PRINT 'Skipping project where pending with PM exceeds hours.';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
        ELSE IF EXISTS (
            SELECT 1
            FROM #CombinedPolicyDetail
            WHERE AuthKey = 'BUH' AND AuthValue = 1 AND EscalationKey = 'BUH' AND DATEDIFF(HOUR, @LastUpdatedTime, GETDATE()) >= EscalationValue
        )
        BEGIN
            PRINT 'Skipping project where pending with BUH exceeds hours.';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
        ELSE IF EXISTS (
            SELECT 1 FROM #CombinedPolicyDetail WHERE AuthKey = 'TH' AND AuthValue = 1
        )
        BEGIN
            PRINT 'Skipping project where pending with TH.';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
        ELSE IF EXISTS (
            SELECT 1 FROM #CombinedPolicyDetail WHERE AuthKey = 'TD' AND AuthValue = 1
        )
        BEGIN
            PRINT 'Skipping project where pending with TD';
            UPDATE DAS_DD_DASProject SET ProjectStatusId = 14 WHERE DASId = @ID;
            UPDATE #DataSummary SET IsProcessed = 1 WHERE ID = @ID;
            INSERT INTO @SkippedProjects VALUES (@ID);
        END
    END

    -- Return the list of skipped project IDs
    SELECT * FROM @SkippedProjects;

    IF OBJECT_ID('tempdb..#TempRoleData') IS NOT NULL  
        DROP TABLE #TempRoleData;

    IF OBJECT_ID('tempdb..#EscalationPolicy') IS NOT NULL  
        DROP TABLE #EscalationPolicy;

    IF OBJECT_ID('tempdb..#CombinedPolicyDetail') IS NOT NULL  
        DROP TABLE #CombinedPolicyDetail;

    IF OBJECT_ID('tempdb..#DataSummary') IS NOT NULL  
        DROP TABLE #DataSummary;

    PRINT 'End : DD_SP_CronJob_CheckAndSkipRequest'
END
GO
