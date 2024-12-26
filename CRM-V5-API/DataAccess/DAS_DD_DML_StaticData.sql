USE PharmaCRM
GO

--CONSTANT queries of DAS_DD_FormData
SET IDENTITY_INSERT DAS_DD_FormData ON;
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(1,'ApprovedOrReject_DAS_SP_ForWEB')
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(2,'DAS')
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(3,'ConsentForm')
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(4,'Project')
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(5,'ProofOfReceipt')
INSERT INTO DAS_DD_FormData (ID, FormName) VALUES(6,'ApprovedOrReject_DAS_SP_ForMobile')
SET IDENTITY_INSERT DAS_DD_FormData OFF;


--CONSTANT queries of DAS_DD_PaymentMode
Delete from DAS_DD_PaymentMode
SET IDENTITY_INSERT DAS_DD_PaymentMode ON;
INSERT INTO DAS_DD_PaymentMode (ID, Mode) VALUES(1,'Online')
INSERT INTO DAS_DD_PaymentMode (ID, Mode) VALUES(2,'Cheque')
SET IDENTITY_INSERT DAS_DD_PaymentMode OFF;
  
  
--CONSTANT queries of DAS_DD_BankData
Delete from DAS_DD_BankData
SET IDENTITY_INSERT DAS_DD_BankData ON;
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (1, 'Habib Bank Limited')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (2, 'National Bank of Pakistan')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (3, 'Habib Metropolitan Bank')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (4, 'Faysal Bank')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (5, 'Allied Bank Limited')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (6, 'Bank Islami')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (7, 'Bank Alfalah')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (8, 'Bank Al Habib')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (9, 'Meezan Bank')
INSERT INTO DAS_DD_BankData (ID,BankName) VALUES (10, 'Standard Chartered')
SET IDENTITY_INSERT DAS_DD_BankData OFF;


--CONSTANT queries of DAS_DD_PoliciesMasterTAB

SET IDENTITY_INSERT DAS_DD_PoliciesMasterTAB ON;
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(1, 'Email Intimation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(2,'Escalation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(3,'Consent Form Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(4,'Vendor Quotation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(5,'Proof of Receipt Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(6,'Rejected DAS')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(7,'Underperforming DAS Responsibility')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(8,'Criteria for DAS Successful')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(9,'Approval Authority')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(10,'Metrics')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(11,'Annual Budgets')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(12,'Project Creation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB (ID, Name) VALUES(13,'Chemist Change Policy')
SET IDENTITY_INSERT DAS_DD_PoliciesMasterTAB OFF;
GO


--CONSTANT queries of DAS_DD_PushNotificationContent
SET IDENTITY_INSERT DAS_DD_PoliciesMasterTAB ON;
INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
    1,
    'New Project Request',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br> [ROLE_NAME]-[TEAM]-[TERRITORY] has created a new Project Request for Doctor [DOCTOR]. Please review and take action.'
);

GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     2,
    'New Multi-Team Project Request',
    '<bold>[NOTIFICATION_LABEL]</bold><br><br> [ROLE_NAME] Performed by -[TEAM] - [TERRITORY] has created a new Project Request for Doctor [DOCTOR] and has invited you to participate. Please review and take action.'
);

GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     3,
    'Project Request Update',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br> The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Approved By [ROLE_NAME] Performed by [TEAM] - [TERRITORY]'
);
GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     4,
    'Project Request Update',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br> The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Rejected by [ROLE_NAME] -  [TEAM] - [TERRITORY].'
);

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     5,
    'New DAS Request',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  [ROLE_NAME] Performed by [TEAM] has created a new DAS Request for Doctor [DOCTOR]. Please review and take action. '
);

GO



INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     6,
    'DAS Request Update',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] Performed by [TEAM] and forwarded to next approval authority. '
);


GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     7,
    'DAS Request Update',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  The DAS Request [DASID] for Doctor [DOCTOR] has been rejected by [ROLE_NAME] Performed by [TEAM]. '
);

GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     8,
    'DAS Request Received',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] Performed by [TEAM] - [TERRITORY]. Please review and take action.  '
);
GO

--added by : Muhammad shoaib on 10 June 2024

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     9,
    'Review Required for Underperfoming DAS',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  Your DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] is not performing well. Please tap here to add comments in the App.'
);
GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     10,
    'Underperforming DAS-Update',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  [ROLE] - [ADDEDBY] DAS Doctor [DOCTOR] [COMMENTS]. '
);
GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     11,
    'Consent Form Required',
    '<bold> [NOTIFICATION_LABEL] </bold><br><br>  You are required to upload the Consent Form against DAS [DAS_ID] - [DOCTOR] in Territory [TERRITORY_NAME] of Team [TEAM].'
);
GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     12,
    'Consent Form has been Uploaded',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  [ROLE] - [UPLOADER_NAME] - [TEAM] has uploaded theConsent Form against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME].'
);
GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     13,
    'Consent Form Refused by Doctor',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  Consent against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been refused by the Doctor. Please acknowledge the refusal and validate the remarks.'
);
GO



INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     14,
    'Consent Form Refusal has been Acknowledgment',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  Refusal againt Consent Form for [DAS_ID] for [DOCTOR] in Territory <TERRITORY_NAME> has been acknowledged by the [ROLE] - [EMP_NAME] in Team [TEAM].'

);
GO



INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     15,
    'Consent Form Delegated',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  Task to upload Consent against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been delegated to you by [ROLE] - [EMP_NAME] in Team [TEAM].'
);
GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     16,
    'Proof of Receipt Required',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br> You are required to upload the Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] of [TEAM].'
);
GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     17,
    'Proof of Receipt Uploaded',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  [ROLE] - [UPLOADER_NAME] - [TEAM] has uploaded the Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME].'
);

GO

INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     18,
    'Proof of Receipt Refused by Doctor',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been refused by the Doctor. Please acknowledge the refusal and validate the remarks.'
);
GO


INSERT INTO DAS_DD_PushNotificationContent
(
    NotificationLabel,
    NotificationSubject,
    NotificationContent
)
VALUES
(
     19,
    'Proof of Receipt Delegated for DAS [DAS_ID]',
	'<bold> [NOTIFICATION_LABEL] </bold><br><br>  Task to upload Proof of Receipt against DAS [DASID] for [DOCTOR] in Territory [TERRITORY_NAME] has been delegated to you by [ROLE] - [EMP_NAME] in Team [TEAM].'
);
SET IDENTITY_INSERT DAS_DD_PoliciesMasterTAB OFF;
GO



-- Insert project status values into DAS_DD_ProjectStatus table
SET IDENTITY_INSERT DAS_DD_ProjectStatus ON;
INSERT INTO DAS_DD_ProjectStatus (Id, Status) VALUES (1,'PendingAtDSM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (2,'PendingAtSM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (3,'Approved')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (4,'PendingAtPM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (5,'PendingAtBUH')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (6,'PendingAtTH')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (7,'PendingAtTD')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (8,'RejectByDSM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (9,'RejectBySM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (10,'RejectByPM')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (11,'RejectByBUH')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (12,'RejectByTH')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (13,'RejectByTD')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (14, 'IsSkip')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (15, 'Unassigned')
INSERT INTO DAS_DD_ProjectStatus (Id,Status) VALUES (16, 'Rejected')
SET IDENTITY_INSERT DAS_DD_ProjectStatus OFF;
Go

Update tblLabelMaster
Set LabelDescription = 'IBAN (PK78HGZC6894976163312974)'
Where Code = 'IBAN' AND Culture = 'en-GB'
GO

SET IDENTITY_INSERT DAS_RoleHierarchyManagement ON;
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (1, 'SPO', 'Sales Promotion Officer', 1, 0, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (2, 'DSM', 'District Sales Manager', 1, 0, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (3, 'SM', 'Sales Manager', 1, 0, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (4, 'PM', 'Product Manager', 0, 1, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (5, 'BUH', 'Business Unit Head', 0, 1, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (6, 'Team Head', 'Team Head', 0, 1, 1)
INSERT INTO DAS_RoleHierarchyManagement (Id, RoleName, Description, IsFieldForce, IsHeadOffice, Active) VALUES (7, 'Team Director', 'Team Director', 0, 1, 1)
SET IDENTITY_INSERT DAS_RoleHierarchyManagement OFF;




    