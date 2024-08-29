USE PharmaCRM
GO

--CONSTANT queries of DAS_DD_FormData
INSERT INTO DAS_DD_FormData VALUES ('ApprovedOrReject_DAS_SP_ForWEB')
INSERT INTO DAS_DD_FormData VALUES ('DAS')
INSERT INTO DAS_DD_FormData VALUES ('ConsentForm')
INSERT INTO DAS_DD_FormData VALUES ('Project')
INSERT INTO DAS_DD_FormData VALUES ('ProofOfReceipt')


--CONSTANT queries of DAS_DD_PaymentMode
INSERT INTO DAS_DD_PaymentMode VALUES ('Online')
INSERT INTO DAS_DD_PaymentMode VALUES ('Cheque')
  
  
--CONSTANT queries of DAS_DD_BankData
INSERT INTO DAS_DD_BankData VALUES ('Habib Bank Limited')
INSERT INTO DAS_DD_BankData VALUES ('National Bank of Pakistan')
INSERT INTO DAS_DD_BankData VALUES ('Habib Metropolitan Bank')
INSERT INTO DAS_DD_BankData VALUES ('Faysal Bank')
INSERT INTO DAS_DD_BankData VALUES ('Allied Bank Limited')
INSERT INTO DAS_DD_BankData VALUES ('Bank Islami')
INSERT INTO DAS_DD_BankData VALUES ('Bank Alfalah')
INSERT INTO DAS_DD_BankData VALUES ('Bank Al Habib')
INSERT INTO DAS_DD_BankData VALUES ('Meezan Bank')
INSERT INTO DAS_DD_BankData VALUES ('Standard Chartered')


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
    '[ROLE_NAME]-[TEAM]-[TERRITORY] has created a new Project Request for Doctor [DOCTOR]. Please review and take action.'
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
    '[ROLE_NAME] - [PERFORMEDBY] -[TEAM] - [TERRITORY] has created a new Project Request for Doctor [DOCTOR] and has invited you to participate. Please review and take action.'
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
    'The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Approved By [ROLE_NAME] - [PERFORMEDBY] - [TEAM] - [TERRITORY]'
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
     5,
    'New DAS Request',
    '[ROLE_NAME] - [PERFORMEDBY] - [TEAM] has created a new DAS Request for Doctor [DOCTOR]. Please review and take action. '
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
    'The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] - [PERFORMEDBY] - [TEAM] and forwarded to next approval authority . '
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
    'The DAS Request [DASID] for Doctor [DOCTOR] has been rejected by [ROLE_NAME] - [PERFORMEDBY] - [TEAM]. '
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
    'The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] - [PERFORMEDBY] - [TEAM] - [TERRITORY]. Please review and take action. '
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
    'Your DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] is not performing well. Please tap here to add comments in the App. '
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
    '[ROLE] - [ADDEDBY] DAS Doctor [DOCTOR] [COMMENTS].'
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
    'You are required to upload the Consent Form against DAS [DAS_ID] - [DOCTOR] in Territory [TERRITORY_NAME] of Team [TEAM].'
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
	'[ROLE] - [UPLOADER_NAME] - [TEAM] has uploaded theConsent Form against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME].'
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
	'Consent against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been refused by the Doctor. Please acknowledge the refusal and validate the remarks.'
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
	'Refusal againt Consent Form for [DAS_ID] for [DOCTOR] in Territory <TERRITORY_NAME> has been acknowledged by the [ROLE] - [EMP_NAME] in Team [TEAM].'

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
	'Task to upload Consent against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been delegated to you by [ROLE] - [EMP_NAME] in Team [TEAM].'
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
	'You are required to upload the Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] of [TEAM].'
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
	'[ROLE] - [UPLOADER_NAME] - [TEAM] has uploaded the Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME].'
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
	'Proof of Receipt against DAS [DAS_ID] for [DOCTOR] in Territory [TERRITORY_NAME] has been refused by the Doctor. Please acknowledge the refusal and validate the remarks.'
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
	'Task to upload Proof of Receipt against DAS [DASID] for [DOCTOR] in Territory [TERRITORY_NAME] has been delegated to you by [ROLE] - [EMP_NAME] in Team [TEAM].'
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
	'The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Rejected by [ROLE_NAME] -  [TEAM] - [TERRITORY].'
);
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
SET IDENTITY_INSERT DAS_DD_ProjectStatus OFF;
Go




