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
     'DAS Approval', 1, 'DAS', 'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved in DAS App', 
    'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved in DAS App', '<body></body>', '<body></body>', 
    '001011', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001011' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'DAS Approval', 2, 'DAS', 'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved in DAS App', 
    'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved in DAS App', '<body></body>', '<body></body>', 
    '001011', 'PharmaCRMv2', 'Dascreationandapproval', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001016' AND EmailCode = 1)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
     'Vendor Quotations', 1, 'DAS', 'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', 
    'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', '<body></body>', '<body></body>', 
    '001016', 'PharmaCRMv2', 'vendorquotation', NULL,'', '', '');
END

IF NOT EXISTS (SELECT 1 FROM TblLog_EmailType WHERE WorkflowCode = '001016' AND EmailCode = 2)
BEGIN
INSERT INTO TblLog_EmailType VALUES (
    'Vendor Quotations', 2, 'DAS', 'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', 
    'DAS  [<%DAS  ID%>] for Team “<%Name of Team%>” has been approved. You need to upload Vendor Quotations in DAS App', '<body></body>', '<body></body>', 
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
