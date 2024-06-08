--added by : Muhammad Areeb on 18 April 2024
IF OBJECT_ID('dbo.DD_Get_DesIdEmpAll', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_Get_DesIdEmpAll
END
GO
Create Procedure DD_Get_DesIdEmpAll
@EmpId int  = 0
AS
	BEGIN
			Select dsgId as DsgId From vEmployeeAll
			Where EmpId = @EmpId
	END
GO