IF OBJECT_ID('dbo.DD_SP_GetFcmToken', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_GetFcmToken
END
GO
CREATE PROCEDURE DD_SP_GetFcmToken
@Designation VARCHAR(50)
AS
BEGIN
	select emp.Name , tk.UserId , tk.FCM_Token ,tk.UDID, emp.EmpId from vEmployeeAll emp
	JOIN DAS_DD_SaveFCMToken tk ON emp.EmpId = tk.empid 
	WHERE Designation = @Designation
END
GO