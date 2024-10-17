IF OBJECT_ID('dbo.DD_SP_GetEscalatedRoleValue', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetEscalatedRoleValue
END
GO

CREATE PROCEDURE DD_SP_GetEscalatedRoleValue
    @Param_ParentRecordID NVARCHAR(MAX),
	@EscalatedFromRole NVARCHAR(MAX) OUTPUT,  -- Output parameter for role
    @CorrespondingValue NVARCHAR(MAX) OUTPUT  -- Output parameter for value
AS
BEGIN
    DECLARE @json NVARCHAR(MAX), 
            @EscalatedFrom NVARCHAR(MAX), 
            @RoleKey NVARCHAR(MAX), 
            @RoleValue NVARCHAR(MAX);

    -- Fetch JSON settings from the PoliciesDetail table for PolicyId = 2 (POR policy)
    SELECT @json = Settings 
    FROM DAS_DD_PoliciesDetailTAB 
    WHERE PolicyId = 2;

    -- Common Table Expression (CTE) to get Status history and LastRole
    WITH StatusHistory AS (
        SELECT Status, DataEntryDateTime, 
               ROW_NUMBER() OVER (ORDER BY DataEntryDateTime DESC) AS RowNum
        FROM DAS_DD_TransactionLogTAB 
        WHERE Code = @Param_ParentRecordID AND FormId = 2
    ),
    LastRole AS (
        SELECT TOP 1  
            CASE Status
                WHEN 1 THEN 'DSM'
                WHEN 3 THEN 'SM'
                WHEN 4 THEN 'PM'
                WHEN 5 THEN 'BUH'
                WHEN 6 THEN 'Team Head'
                WHEN 7 THEN 'Team Director'
                ELSE ''  -- Fallback for any unmatched status
            END AS StatusDescription
        FROM StatusHistory
        WHERE Status != 14 
        AND DataEntryDateTime < (
            SELECT DataEntryDateTime 
            FROM DAS_DD_TransactionLogTAB 
            WHERE Status = 14 
            ORDER BY DataEntryDateTime DESC 
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
        )
        ORDER BY DataEntryDateTime DESC
    )
    
    -- Get the LastRole description
    SELECT @EscalatedFrom = StatusDescription 
    FROM LastRole;

    -- Now use @EscalatedFrom to get the corresponding value from the JSON
    SET @RoleKey = @EscalatedFrom;

    -- Get the corresponding value from the JSON based on the LastRole key
    SELECT @RoleValue = JSON_VALUE(@json, '$.' + @RoleKey);

    -- Return the results
    -- Assign output parameters
    SET @EscalatedFromRole = @RoleKey;
    SET @CorrespondingValue = @RoleValue;
END
