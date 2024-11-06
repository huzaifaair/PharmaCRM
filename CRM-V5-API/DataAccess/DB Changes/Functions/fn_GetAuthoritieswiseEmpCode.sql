CREATE FUNCTION dbo.fn_GetAuthoritieswiseEmpCode()
RETURNS @EmployeeCodesTable TABLE
(
    EmployeeCode NVARCHAR(50)
)
AS
BEGIN
    DECLARE @EmailIntimationPolicy NVARCHAR(MAX);
    DECLARE @Employees NVARCHAR(MAX);
    DECLARE @EmployeeCode NVARCHAR(50);
    DECLARE @Index INT = 0;
    DECLARE @Continue BIT = 1;

    -- Retrieve the email intimation policy
    SELECT @EmailIntimationPolicy = Settings 
    FROM DAS_DD_PoliciesDetailTAB 
    WHERE PolicyId = 1; --email intimation policy
    
    -- Extract Employees array as a string
    SELECT @Employees = JSON_QUERY(@EmailIntimationPolicy, '$."ProjectAndDAS"."Employees"');

    -- Loop through the employees array
    WHILE @Continue = 1
    BEGIN
        -- Extract the EmployeeCode at the current index
        SET @EmployeeCode = JSON_VALUE(@Employees, CONCAT('$[', @Index, '].EmployeeCode'));
        
        -- If no EmployeeCode is found, exit the loop
        IF @EmployeeCode IS NULL
        BEGIN
            SET @Continue = 0;
        END
        ELSE
        BEGIN
            -- Insert the EmployeeCode into the table variable
            INSERT INTO @EmployeeCodesTable (EmployeeCode) VALUES (@EmployeeCode);
            
            -- Increment the index to check the next employee
            SET @Index = @Index + 1;
        END
    END;

    -- Return the table variable with employee codes
    RETURN;
END;
