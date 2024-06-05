IF OBJECT_ID('dbo.DD_SP_PoliciesMasterOrDetail', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.DD_SP_PoliciesMasterOrDetail
END
GO


Create Procedure DD_SP_PoliciesMasterOrDetail
	@PoliciesId int ,
	@Settings nvarchar(Max) ,
	@DataEntryEditUserId int 
	AS
		BEGIN
			IF Exists (Select * From DAS_DD_PoliciesDetailTAB Where PolicyId = @PoliciesId)
			BEGIN
				Update DAS_DD_PoliciesDetailTAB 
				Set Settings = @Settings , DataEntryEditDateTime = GETDATE() , DataEntryEditUserId = @DataEntryEditUserId
				Where PolicyId = @PoliciesId
				Select 1 as UpdateSuccess
			END
			ELSE
			BEGIN
				Insert DAS_DD_PoliciesDetailTAB (PolicyId , Settings , DataEntryEditUserId , DataEntryEditDateTime)
				Values (@PoliciesId , @Settings , @DataEntryEditUserId , GETDATE())
				Select 1 as SaveSuccess
			END
		END
GO
