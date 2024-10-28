IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001001' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001001', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001001' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation', 2, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001001', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001002' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation / Approval', 1, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001002', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001002' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation / Approval', 2, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001002', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001003' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Request Creation / Approval', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001003', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001003' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation / Approval', 2, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001003', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001004' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Request Creation / Approval', 1, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001004', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001004' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation / Approval', 2, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001004', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001005' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Request Creation / Approval', 1, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001005', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001005' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Request Creation / Approval', 2, 'DAS', 'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', 
    'DAS Request [<%DAS ID%>] for Team “<%Name of Team belonging to the Approver%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001005', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001006' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Approval', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001006', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001006' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Approval', 2, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” requires your approval in DAS App', '<body></body>', '<body></body>', 
    '001006', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001007' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Upon Rejection of Project', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001007', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001007' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Upon Rejection of Project', 2, 'DAS', 'Project Request [<%Project ID%>] of Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001007', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001008' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Rejection', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001008', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001008' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Rejection', 2, 'DAS', 'Project Request [<%Project ID%>] of Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001008', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001009' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Rejection', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001009', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001009' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Rejection', 2, 'DAS', 'Project Request [<%Project ID%>] of Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001009', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001010' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Rejection', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001010', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001010' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Rejection', 2, 'DAS', 'Project Request [<%Project ID%>] of Team “<%Name of Team%>” has been Disapproved in DAS App', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been Disapproved in DAS App', '<body></body>', '<body></body>', 
    '001010', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001011' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Approval', 1, 'DAS', 'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved in DAS App', 
    'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved in DAS App', '<body></body>', '<body></body>', 
    '001011', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001011' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Approval', 2, 'DAS', 'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved in DAS App', 
    'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved in DAS App', '<body></body>', '<body></body>', 
    '001011', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001012' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Escalate Request', 1, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been escalated to you since it was not attended in <%hours defined in policy form%> by <%from whom this is escalated%>', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been escalated to you since it was not attended in <%hours defined in policy form%> by <%from whom this is escalated%>', '<body></body>', '<body></body>', 
    '001012', 'PharmaCRMv2', 'autoskippingapprovalpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001012' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Escalate Request', 2, 'DAS', 'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been escalated to you since it was not attended in <%hours defined in policy form%> by <%from whom this is escalated%>', 
    'Project Request [<%Project ID%>] for Team “<%Name of Team%>” has been escalated to you since it was not attended in <%hours defined in policy form%> by <%from whom this is escalated%>', '<body></body>', '<body></body>', 
    '001012', 'PharmaCRMv2', 'autoskippingapprovalpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001016' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Vendor Quotations', 1, 'DAS', 'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', 
    'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', '<body></body>', '<body></body>', 
    '001016', 'PharmaCRMv2', 'vendorquotation', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001016' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Vendor Quotations', 2, 'DAS', 'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', 
    'DAS  [<%DAS ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', '<body></body>', '<body></body>', 
    '001016', 'PharmaCRMv2', 'vendorquotation', NULL,'', '', '');
END
IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001017' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Vendor Quotations', 1, 'DAS', 'Vendor Quotations have been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%>', 
    'Vendor Quotations have been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%>', '<body></body>', '<body></body>', 
    '001017', 'PharmaCRMv2', 'vendorquotation', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001017' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Vendor Quotations', 2, 'DAS', 'Vendor Quotations have been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%>', 
    'Vendor Quotations have been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%>', '<body></body>', '<body></body>', 
    '001017', 'PharmaCRMv2', 'vendorquotation', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001018' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS Final Approval', 1, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%> is approved. Consent Form needs to be uploaded in the App', 
     'DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%> is approved. Consent Form needs to be uploaded in the App', '<body></body>', '<body></body>', 
    '001018', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001018' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Final Approval', 2, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%> is approved. Consent Form needs to be uploaded in the App', 
     'DAS (<%DAS ID%>) of <%Name of Team%> by <%Name of person%> is approved. Consent Form needs to be uploaded in the App', '<body></body>', '<body></body>', 
    '001018', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001019' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Consent Form Uploaded', 1, 'DAS', 'Consent form has been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> in PharmaCRM', 
     'Consent form has been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> in PharmaCRM', '<body></body>', '<body></body>', 
    '001019', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001019' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Consent Form Uploaded', 2, 'DAS', 'Consent form has been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> in PharmaCRM', 
     'Consent form has been uploaded for DAS (<%DAS ID%>) of <%Name of Team%> in PharmaCRM', '<body></body>', '<body></body>', 
    '001019', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001020' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Consent Form', 1, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> Team requires Consent Form to be uploaded by you in PharmaCRM', 
     'DAS (<%DAS ID%>) of <%Name of Team%> Team requires Consent Form to be uploaded by you in PharmaCRM', '<body></body>', '<body></body>',  
    '001020', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001020' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Consent Form', 2, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> Team requires Consent Form to be uploaded by you in PharmaCRM', 
     'DAS (<%DAS ID%>) of <%Name of Team%> Team requires Consent Form to be uploaded by you in PharmaCRM', '<body></body>', '<body></body>', 
    '001020', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001021' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Consent Form Refusal', 1, 'DAS', 'Consent form has been refused by Doctor for DAS (<%DAS ID%>) of <%Name of Team%> Team', 
     'Consent form has been refused by Doctor forDAS (<%DAS ID%>) of <%Name of Team%> Team', '<body></body>', '<body></body>',  
    '001021', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001021' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Consent Form Refusal', 2, 'DAS', 'Consent form has been refused by Doctor for DAS (<%DAS ID%>) of <%Name of Team%> Team', 
     'Consent form has been refused by Doctor forDAS (<%DAS ID%>) of <%Name of Team%> Team', '<body></body>', '<body></body>', 
    '001021', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001022' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Consent Form – Uploading / Refusal', 1, 'DAS', 'Change in Title of Account is requested for DAS Request [<%DAS ID%>] by <%Name of Requester%> [<%his Role%>]', 
     'Change in Title of Account is requested for DAS Request [<%DAS ID%>] by <%Name of Requester%> [<%his Role%>]', '<body></body>', '<body></body>',  
    '001022', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001022' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Consent Form – Uploading / Refusal', 2, 'DAS', 'Change in Title of Account is requested for DAS Request [<%DAS ID%>] by <%Name of Requester%> [<%his Role%>]', 
     'Change in Title of Account is requested for DAS Request [<%DAS ID%>] by <%Name of Requester%> [<%his Role%>]', '<body></body>', '<body></body>', 
    '001022', 'PharmaCRMv2', 'consentformpolicy', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001023' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Proof Of Receipt – Upload', 1, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team is approved. Proof of Receipt needs to be uploaded in PharmaCRM ', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team is approved. Proof of Receipt needs to be uploaded in PharmaCRM ', '<body></body>', '<body></body>',  
    '001023', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001023' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Proof Of Receipt – Upload', 2, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team is approved. Proof of Receipt needs to be uploaded in PharmaCRM ', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team is approved. Proof of Receipt needs to be uploaded in PharmaCRM ', '<body></body>', '<body></body>', 
    '001023', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001024' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Proof Of Receipt – Upload', 1, 'DAS', 'Proof of Receipt has been uploaded for DAS [<%DAS ID%>] of <%Name of Team%> Team in PharmaCRM ', 
     'Proof of Receipt has been uploaded for DAS [<%DAS ID%>] of <%Name of Team%> Team in PharmaCRM ', '<body></body>', '<body></body>',  
    '001024', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001024' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Proof Of Receipt – Upload', 2, 'DAS', 'Proof of Receipt has been uploaded for DAS [<%DAS ID%>] of <%Name of Team%> Team in PharmaCRM ', 
     'Proof of Receipt has been uploaded for DAS [<%DAS ID%>] of <%Name of Team%> Team in PharmaCRM ', '<body></body>', '<body></body>', 
    '001024', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001025' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Proof Of Receipt – Refusal', 1, 'DAS', 'Proof of Receipt has been refused by Doctor for DAS [<%DAS ID%>] of <%Name of Team%> Team ', 
     'Proof of Receipt has been refused by Doctor for DAS [<%DAS ID%>] of <%Name of Team%> Team ', '<body></body>', '<body></body>',  
    '001025', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001025' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Proof Of Receipt – Refusal', 2, 'DAS', 'Proof of Receipt has been refused by Doctor for DAS [<%DAS ID%>] of <%Name of Team%> Team ', 
     'Proof of Receipt has been refused by Doctor for DAS [<%DAS ID%>] of <%Name of Team%> Team ', '<body></body>', '<body></body>', 
    '001025', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END




IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001026' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Proof Of Receipt – Upload', 1, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team } Team requires Proof of Receipt to be uploaded by you in PharmaCRM', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team } Team requires Proof of Receipt to be uploaded by you in PharmaCRM', '<body></body>', '<body></body>',  
    '001026', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001026' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Proof Of Receipt – Upload', 2, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team } Team requires Proof of Receipt to be uploaded by you in PharmaCRM', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team } Team requires Proof of Receipt to be uploaded by you in PharmaCRM', '<body></body>', '<body></body>', 
    '001026', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001027' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Proof Of Receipt – Upload', 1, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team requires Proof of Receipt against <%Installment number%> Installment in PharmaCRM', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team requires Proof of Receipt against <%Installment number%> Installment in PharmaCRM', '<body></body>', '<body></body>',  
    '001027', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001027' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Proof Of Receipt – Upload', 2, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team requires Proof of Receipt against <%Installment number%> Installment in PharmaCRM', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team requires Proof of Receipt against <%Installment number%> Installment in PharmaCRM', '<body></body>', '<body></body>', 
    '001027', 'PharmaCRMv2', 'proofofreceiptdoctor', NULL,'', '', '');
END


IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001028' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Underperforming DAS', 1, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team is underperforming ', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team is underperforming ', '<body></body>', '<body></body>',  
    '001028', 'PharmaCRMv2', 'underperformingdasresponsibility', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001028' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Underperforming DAS', 2, 'DAS', 'DAS [<%DAS ID%>] of <%Name of Team%> Team is underperforming ', 
     'DAS [<%DAS ID%>] of <%Name of Team%> Team is underperforming ', '<body></body>', '<body></body>', 
    '001028', 'PharmaCRMv2', 'underperformingdasresponsibility', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001029' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Underperforming DAS Review', 1, 'DAS', ' Comments added for DAS [<%DAS ID%>] in PharmaCRM', 
     'Comments added for DAS [<%DAS ID%>] in PharmaCRM', '<body></body>', '<body></body>',  
    '001029', 'PharmaCRMv2', 'underperformingdasresponsibility', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001029' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Underperforming DAS Review', 2, 'DAS', ' Comments added for DAS [<%DAS ID%>] in PharmaCRM', 
     ' Comments added for DAS [<%DAS ID%>] in PharmaCRM', '<body></body>', '<body></body>', 
    '001029', 'PharmaCRMv2', 'underperformingdasresponsibility', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001030' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'DAS verification', 1, 'DAS', 'DAS verified with Doctors yesterday', 
     'DAS verified with Doctors yesterday', '<body></body>', '<body></body>',  
    '001030', 'PharmaCRMv2', 'dasverification', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001030' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS verification', 2, 'DAS', 'DAS verified with Doctors yesterday', 
     'DAS verified with Doctors yesterday', '<body></body>', '<body></body>', 
    '001030', 'PharmaCRMv2', 'dasverification', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001031' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Closing Approved DAS', 1, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> was created on <%Date%>. It has just been marked as Closed by <%Name of Employee%>', 
     'DAS (<%DAS ID%>) of <%Name of Team%> was created on <%Date%>. It has just been marked as Closed by <%Name of Employee%>', '<body></body>', '<body></body>',  
    '001031', 'PharmaCRMv2', 'closingapproveddas', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001031' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Closing Approved DAS', 2, 'DAS', 'DAS (<%DAS ID%>) of <%Name of Team%> was created on <%Date%>. It has just been marked as Closed by <%Name of Employee%>', 
     'DAS (<%DAS ID%>) of <%Name of Team%> was created on <%Date%>. It has just been marked as Closed by <%Name of Employee%>', '<body></body>', '<body></body>', 
    '001031', 'PharmaCRMv2', 'closingapproveddas', NULL,'', '', '');
END
