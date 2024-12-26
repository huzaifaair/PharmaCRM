IF OBJECT_ID('dbo.DD_Get_TeamEmpAll', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_Get_TeamEmpAll
END
GO
CREATE PROCEDURE DD_Get_TeamEmpAll
@DsgId int  = 0,
@TeamId int  = 0
AS
	BEGIN
			Select vEmployeeAll.EmpId , vEmployeeAll.Name , vEmployeeAll.dsgId as DsgId , vEmployeeAll.Designation , vEmployeeAll.Department as Team 
			From vEmployeeAll
			Left Join TblEmpTeamsNew on TblEmpTeamsNew.EmpId = vEmployeeAll.EmpId
			Where dsgId = @DsgId And TblEmpTeamsNew.TeamId = @TeamId
	END
GO
