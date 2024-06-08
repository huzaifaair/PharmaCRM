--added by : Muhammad Shoab on 14 March 2024---
-- Check if the stored procedure exists
IF OBJECT_ID('dbo.DD_SP_GetTeamAndTerritoriesByEmployeeId', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetTeamAndTerritoriesByEmployeeId
END
GO

-- Create the stored procedure
CREATE PROCEDURE dbo.DD_SP_GetTeamAndTerritoriesByEmployeeId
	@EmployeeId NVARCHAR(50)
AS
	BEGIN
		SELECT T.*, TM.TerritoryID, TM.TerritoryName, SS_Team.Name
        FROM TblEmpTeamsNew AS T
        JOIN tblTerritoryMasterNew AS TM ON T.TeamId = TM.TeamId
        JOIN SS_Team ON T.TeamId = SS_Team.TeamId
        WHERE T.EmpId = @EmployeeId
	END
GO