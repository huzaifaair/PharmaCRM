
 ---------------------------------------------DAS Creation---------------------------------------------------------------------------
USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='FellowApprover' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('FellowApprover','Fellow Approver','en-GB',null)
 
GO

USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='FellowApprover' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('FellowApprover','Fellow Approver','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='FellowApprover' and formid='dascreationandapproval')
	insert into tbllabeldetailformwise (Code,formid) values ('FellowApprover','dascreationandapproval')
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='BeneficiaryEmployeeType' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('BeneficiaryEmployeeType','Beneficiary Employee Type','en-GB',null)
 
GO

USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='BeneficiaryEmployeeType' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('BeneficiaryEmployeeType','Beneficiary Employee Type','ar-SA',null)
GO
USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='BeneficiaryEmployeeType' and formid='dascreationandapproval')
	insert into tbllabeldetailformwise (Code,formid) values ('BeneficiaryEmployeeType','dascreationandapproval')
GO

 ---------------------------------------------Chemist Change---------------------------------------------------------------------------
 USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='lblReset' and formid='chemistchange')
	insert into tbllabeldetailformwise (Code,formid) values ('lblReset','chemistchange')
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='Share%' and formid='chemistchange')
 insert into tbllabeldetailformwise (Code,formid) values ('Share%','chemistchange')

 GO

USE [PharmaCRM]
GO 

 if not exists(select * from tbllabeldetailformwise where code='lblReset' and formid='closingapproveddas')
	insert into tbllabeldetailformwise (Code,formid) values ('lblReset','closingapproveddas')

GO

USE [PharmaCRM]
GO 

 if not exists(select * from tbllabeldetailformwise where code='RecordPerPage' and formid='closingapproveddas')
	insert into tbllabeldetailformwise (Code,formid) values ('RecordPerPage','closingapproveddas')

GO

USE [PharmaCRM]
GO 

 if not exists(select * from tbllabeldetailformwise where code='RecordsPerPage' and formid='closingapproveddas')
	insert into tbllabeldetailformwise (Code,formid) values ('RecordsPerPage','closingapproveddas')

GO


 ---------------------------------------------Vendor Quotation---------------------------------------------------------------------------

 USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='Employee' and formid='quotationpolicy')
	insert into tbllabeldetailformwise (Code,formid) values ('Employee','quotationpolicy')
GO