
USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100001)
	Insert into TblSetupsDetail values (100001,'1001',85, 'DAS Request Creation',1,1); --1a
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100002)
Insert into TblSetupsDetail values (100002,'1002',85, 'DAS Request Creation / Approval',1,1); --1b
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100003)
Insert into TblSetupsDetail values (100003,'1003',85, 'DAS Request Creation / Approval',1,1); --1c
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100004)
Insert into TblSetupsDetail values (100004,'1004',85, 'DAS Request Creation',1,1); --1d
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100005)
Insert into TblSetupsDetail values (100005,'1005',85, 'DAS Request Creation / Approval',1,1); --1e
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100006)
Insert into TblSetupsDetail values (100006,'1006',85, 'DAS Approval',1,1); --1g
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100007)
Insert into TblSetupsDetail values (100007,'1007',85, 'Upon Rejection of Project',1,1); --1h
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100008)
Insert into TblSetupsDetail values (100008,'1008',85, 'DAS Rejection',1,1); --1i
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100009)
Insert into TblSetupsDetail values (100009,'1009',85, 'DAS Rejection',1,1); --1j
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100010)
Insert into TblSetupsDetail values (100010,'1010',85, 'DAS Rejection',1,1); --1k
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100011)
Insert into TblSetupsDetail values (100011,'1011',85, 'DAS Approval',1,1); --1l
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100012)
Insert into TblSetupsDetail values (100012,'1012',85, 'Escalate Request',1,1); --1m
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100013)
Insert into TblSetupsDetail values (100013,'1013',85, 'Product Transfer',1,1); --1n
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100014)
Insert into TblSetupsDetail values (100014,'1014',85, 'Product Transfer',1,1); --1p
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100015)
Insert into TblSetupsDetail values (100015,'1015',85, 'Product Transfer',1,1); --1o
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100016)
Insert into TblSetupsDetail values (100016,'1016',85, 'Vendor Quotations',1,1); --1q
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100017)
Insert into TblSetupsDetail values (100017,'1017',85, 'Vendor Quotations',1,1); --1r
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100018)
Insert into TblSetupsDetail values (100018,'1018',85, 'DAS Final Approval',1,1); --2a
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100019)
Insert into TblSetupsDetail values (100019,'1019',85, 'Consent Form Uploaded',1,1); --2b
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100020)
Insert into TblSetupsDetail values (100020,'1020',85, 'Consent Form',1,1); --2c
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100021)
Insert into TblSetupsDetail values (100021,'1021',85, 'Consent Form Refusal',1,1); --2d
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100022)
Insert into TblSetupsDetail values (100022,'1022',85, 'Consent Form – Uploading / Refusal',1,1); --2e


GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100023)
Insert into TblSetupsDetail values (100023,'1023',85, 'Proof Of Receipt – Upload',1,1); --3a

GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100024)
Insert into TblSetupsDetail values (100024,'1024',85, 'Proof Of Receipt – Upload',1,1); --3b

GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100025)
Insert into TblSetupsDetail values (100025,'1025',85, 'Proof Of Receipt – Refusal',1,1); --3c

GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100026)
Insert into TblSetupsDetail values (100026,'1026',85, 'Proof Of Receipt – Upload',1,1); --3d

GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100027)
Insert into TblSetupsDetail values (100027,'1027',85, 'Proof Of Receipt – Upload',1,1); --3e

GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100028)
Insert into TblSetupsDetail values (100028,'1028',85, 'Underperforming DAS',1,1); --4a
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100029)
Insert into TblSetupsDetail values (100029,'1029',85, 'Underperforming DAS Review',1,1); --4b
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100030)
Insert into TblSetupsDetail values (100030,'1030',85, 'DAS verification',1,1); --5a
GO
USE [PharmaCRM]
GO 
 if not exists(select * from TblSetupsDetail where sdlid=100031)
	Insert into TblSetupsDetail values (100031,'1031',85, 'Closing Approved DAS',1,1); --6a
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1001')
Insert into TblStartupUtilitySetups values ('1001', 'DAS Request Creation',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1002')
Insert into TblStartupUtilitySetups values ('1002', 'DAS Request Creation / Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1003')
Insert into TblStartupUtilitySetups values ('1003', 'DAS Request Creation / Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1004')
Insert into TblStartupUtilitySetups values ('1004', 'DAS Request Creation',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1005')
Insert into TblStartupUtilitySetups values ('1005', 'DAS Request Creation / Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1006')
Insert into TblStartupUtilitySetups values ('1006', 'DAS Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1007')
Insert into TblStartupUtilitySetups values ('1007', 'Upon Rejection of Project',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1008')
Insert into TblStartupUtilitySetups values ('1008', 'DAS Rejection',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1009')
Insert into TblStartupUtilitySetups values ('1009', 'DAS Rejection',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1010')
Insert into TblStartupUtilitySetups values ('1010', 'DAS Rejection',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1011')
Insert into TblStartupUtilitySetups values ('1011', 'DAS Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1012')
Insert into TblStartupUtilitySetups values ('1012', 'Escalate Request',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1013')
Insert into TblStartupUtilitySetups values ('1013', 'Product Transfer',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1014')
Insert into TblStartupUtilitySetups values ('1014', 'Product Transfer',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1015')
Insert into TblStartupUtilitySetups values ('1015', 'Product Transfer',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1016')
Insert into TblStartupUtilitySetups values ('1016', 'Vendor Quotations',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1017')
Insert into TblStartupUtilitySetups values ('1017', 'Vendor Quotations',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1018')
Insert into TblStartupUtilitySetups values ('1018', 'DAS Final Approval',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1019')
Insert into TblStartupUtilitySetups values ('1019', 'Consent Form Uploaded',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1020')
Insert into TblStartupUtilitySetups values ('1020', 'Consent Form',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1021')
Insert into TblStartupUtilitySetups values ('1021', 'Consent Form Refusal',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1022')
Insert into TblStartupUtilitySetups values ('1022', 'Consent Form – Uploading / Refusal',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1023')
Insert into TblStartupUtilitySetups values ('1023', 'Proof Of Receipt – Upload',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1024')
Insert into TblStartupUtilitySetups values ('1024', 'Proof Of Receipt – Upload',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1025')
Insert into TblStartupUtilitySetups values ('1025', 'Proof Of Receipt – Refusal',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1026')
Insert into TblStartupUtilitySetups values ('1026', 'Proof Of Receipt – Upload',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1027')
Insert into TblStartupUtilitySetups values ('1027', 'Proof Of Receipt – Upload',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1028')
Insert into TblStartupUtilitySetups values ('1028', 'Underperforming DAS',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1029')
Insert into TblStartupUtilitySetups values ('1029', 'Underperforming DAS Review',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1030')
Insert into TblStartupUtilitySetups values ('1030', 'DAS verification',85,'Work Flow Type');
GO

USE [PharmaCRM]
GO 
 if not exists(select * from TblStartupUtilitySetups where code='1031')
Insert into TblStartupUtilitySetups values ('1031', 'Closing Approved DAS',85,'Work Flow Type');
GO

--just 1 entry needed
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100001 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100001,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,1,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100002 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100002,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,1,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100003 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100003,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100004 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100004,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100005 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100005,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100006 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100006,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100007 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100007,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100008 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100008,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100009 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100009,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100010 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100010,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100011 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100011,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100012 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100012,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100013 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100013,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100014 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100014,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100015 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100015,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100016 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100016,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100017 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100017,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)

GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100018 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100018,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100019 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100019,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100020 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100020,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100021 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100021,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100022 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100022,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100023 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100023,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100024 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100024,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100025 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100025,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100026 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100026,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100027 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100027,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100028 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100028,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100029 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100029,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100030 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100030,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,0,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO

USE [PharmaCRM]
GO 
if not exists(select * from TblHRPolicyDetail where WFlowTypeId=100031 AND AuthorityType = 4)
Insert into TblHRPolicyDetail values(1,100031,4,47,1,292,0,NULL,NULL,1,NULL,0,1,1,'','',0,1,0,NULL,'WorkFlowSetup',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'PharmaCRMV2',0,1,1,1,1,NULL,NULL,25,NULL,NULL,NULL)
GO
