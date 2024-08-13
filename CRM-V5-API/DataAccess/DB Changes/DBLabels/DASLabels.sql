 ---------------------------------------------DAS Creation---------------------------------------------------------------------------
 
 if not exists(select * from tblLabelMaster where LabelDescription='FellowApprover' and Culture='en-GB')
 insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('FellowApprover','Fellow Approver','en-GB',null)
if not exists(select * from tblLabelMaster where LabelDescription='FellowApprover' and Culture='ar-SA')
 insert into tblLabelMaster (Code,LabelDescription,Culture,IsCustomizable) values ('FellowApprover','Fellow Approver','ar-SA',null)


 if not exists(select * from tbllabeldetailformwise where code='FellowApprover' and formid='dascreationandapproval')
 insert into tbllabeldetailformwise (Code,formid) values ('FellowApprover','dascreationandapproval')


 ---------------------------------------------Chemist Change---------------------------------------------------------------------------
 if not exists(select * from tbllabeldetailformwise where code='lblReset' and formid='chemistchange')
 insert into tbllabeldetailformwise (Code,formid) values ('lblReset','chemistchange')

 if not exists(select * from tbllabeldetailformwise where code='Share%' and formid='chemistchange')
 insert into tbllabeldetailformwise (Code,formid) values ('Share%','chemistchange')

 if not exists(select * from tbllabeldetailformwise where code='lblReset' and formid='closingapproveddas')
insert into tbllabeldetailformwise (Code,formid) values ('lblReset','closingapproveddas')