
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

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas','Vendor Quotations options will be mandatory and visible if beneficiary is selected as ','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas','Vendor Quotations options will be mandatory and visible if beneficiary is selected as ','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas' and formid='quotationpolicy')
	insert into tbllabeldetailformwise (Code,formid) values ('VendorQuotationsoptionswillbemandatoryandvisibleifbeneficiaryisselectedas','quotationpolicy')
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='ForanyDASrequest' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('ForanyDASrequest','For any DAS request','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='ForanyDASrequest' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('ForanyDASrequest','For any DAS request','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='ForanyDASrequest' and formid='quotationpolicy')
	insert into tbllabeldetailformwise (Code,formid) values ('ForanyDASrequest','quotationpolicy')
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='willberesponsibletoattachquotations' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('willberesponsibletoattachquotations',' will be responsible to attach quotations ','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='willberesponsibletoattachquotations' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('willberesponsibletoattachquotations',' will be responsible to attach quotations ','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='willberesponsibletoattachquotations' and formid='quotationpolicy')
	insert into tbllabeldetailformwise (Code,formid) values ('willberesponsibletoattachquotations','quotationpolicy')
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='VendorQuotationRequirement' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('VendorQuotationRequirement','Vendor Quotation is mandatory if "Vendor (Local)" is selected or if "Employee (Field Force)" selects "Vendor."','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='VendorQuotationRequirement' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('VendorQuotationRequirement','Vendor Quotation is mandatory if "Vendor (Local)" is selected or if "Employee (Field Force)" selects "Vendor."','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='VendorQuotationRequirement' and formid='quotationpolicy')
	insert into tbllabeldetailformwise (Code,formid) values ('VendorQuotationRequirement','quotationpolicy')
GO

 ---------------------------------------------Rejected DAS - Visibility Policy---------------------------------------------------------------------------
USE [PharmaCRM]
GO 
Update tblLabelMaster
SET LabelDescription = 'If a Project or DAS is rejected, show as "TBD" in Mobile App to field force and “Rejected” in Web App'
Where Code = 'IfaDASisrejectedshowasTBDinMobileApptofieldforceandRejectedinWebApp'
GO


 ---------------------------------------------Project Creation Policy ---------------------------------------------------------------------------
 

Update tblLabelMaster
SET LabelDescription = 'Mobile App should allow users in Roles of '
Where Code = 'MobileAppshouldallow'

USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='tocreateProjectRequestwithoutrequiringDASRequest' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('tocreateProjectRequestwithoutrequiringDASRequest','to create Project Request without requiring DAS Request. ','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='tocreateProjectRequestwithoutrequiringDASRequest' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('tocreateProjectRequestwithoutrequiringDASRequest','to create Project Request without requiring DAS Request. ','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='tocreateProjectRequestwithoutrequiringDASRequest' and formid='projectcreation')
	insert into tbllabeldetailformwise (Code,formid) values ('tocreateProjectRequestwithoutrequiringDASRequest','projectcreation')
GO


USE [PharmaCRM]
GO 
 if not exists(select * from tblLabelMaster where Code='ContinuedDescription' and Culture='en-GB')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('ContinuedDescription','So, if a Project Request is created by these users, App will send the Request for Approval without requiring DAS Request to be created. For users which do not fall in the selected Roles, they will have to create Project as well as DAS Request in Mobile App before it is sent for approval.','en-GB',null)
 
GO
USE [PharmaCRM]
GO 
if not exists(select * from tblLabelMaster where Code='ContinuedDescription' and Culture='ar-SA')
	insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('ContinuedDescription','So, if a Project Request is created by these users, App will send the Request for Approval without requiring DAS Request to be created. For users which do not fall in the selected Roles, they will have to create Project as well as DAS Request in Mobile App before it is sent for approval.','ar-SA',null)
GO

USE [PharmaCRM]
GO 
 if not exists(select * from tbllabeldetailformwise where code='ContinuedDescription' and formid='projectcreation')
	insert into tbllabeldetailformwise (Code,formid) values ('ContinuedDescription','projectcreation')
GO
