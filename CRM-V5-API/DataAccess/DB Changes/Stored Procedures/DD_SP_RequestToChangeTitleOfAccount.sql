IF OBJECT_ID('dbo.DD_SP_RequestToChangeTitleOfAccount', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_RequestToChangeTitleOfAccount
END
GO

--added by : Muhammad Shoaib On 14 May 2024


CREATE PROCEDURE DD_SP_RequestToChangeTitleOfAccount
@DasId int = 0,
@RequestedAccountTitle nvarchar(max) = null
AS
BEGIN
	Update DAS_DD_DASProject
	Set IsRequestChangeTitleAcc = 1, RequestChangeTitleAcc = @RequestedAccountTitle
	Where DASId = @DasId 

END
GO
