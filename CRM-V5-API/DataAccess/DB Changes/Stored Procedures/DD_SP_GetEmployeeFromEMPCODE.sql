
IF OBJECT_ID('dbo.DD_SP_GetEmployeeFromEMPCODE', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetEmployeeFromEMPCODE
END
GO


Create Procedure DD_SP_GetEmployeeFromEMPCODE
@EmpCode varchar(250) = ''
AS
BEGIN
	Select EmpCode , [Name] as EmpName From vEmployeeAll
	Where EmpCode = @EmpCode
END
Go