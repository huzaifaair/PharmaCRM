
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
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Email Intimation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Escalation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Consent Form Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Vendor Quotation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Proof of Receipt Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Rejected DAS')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Underperforming DAS Responsibility')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Criteria for DAS Successful')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Approval Authority')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Metrics')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Annual Budgets')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Project Creation Policy')
INSERT INTO DAS_DD_PoliciesMasterTAB VALUES('Chemist Change Policy')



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
    '[NOTIFICATION_LABEL]' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL]<bold>' + CHAR(13) + CHAR(10) +
    '[ROLE_NAME] Performed by -[TEAM] - [TERRITORY] has created a new Project Request for Doctor [DOCTOR] and has invited you to participate. Please review and take action.'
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
    'The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Approved By [ROLE_NAME] Performed by [TEAM] - [TERRITORY]'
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
    '[ROLE_NAME] Performed by [TEAM] has created a new DAS Request for Doctor [DOCTOR]. Please review and take action. '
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
    'The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] Performed by [TEAM] and forwarded to next approval authority . '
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
    'The DAS Request [DASID] for Doctor [DOCTOR] has been rejected by [ROLE_NAME] Performed by [TEAM]. '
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
    'The DAS Request [DASID] for Doctor [DOCTOR] has been approved by [ROLE_NAME] Performed by [TEAM] - [TERRITORY]. Please review and take action. '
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +    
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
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
    '[NOTIFICATION_LABEL] <bold>' + CHAR(13) + CHAR(10) +
	'The Project Request [PROJECT_ID] for Doctor [DOCTOR] has been Rejected by [ROLE_NAME] -  [TEAM] - [TERRITORY].'
);
GO

-- Insert project status values into DAS_DD_ProjectStatus table
INSERT INTO DAS_DD_ProjectStatus (Status)
VALUES 
    ('PendingAtDSM'),
    ('PendingAtSM'),
	('Approved'),
    ('PendingAtPM'),
    ('PendingAtBUH'),
    ('PendingAtTH'),
    ('PendingAtTD'),
    ('RejectByDSM'),
    ('RejectBySM'),
    ('RejectByPM'),
    ('RejectByBUH'),
    ('RejectByTH'),
    ('RejectByTD'),
	('IsSkip');
GO




