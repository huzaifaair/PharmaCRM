using System.ComponentModel;

namespace CRM_V5_API.Models
{
    public enum enProjectStatus
    {
        PendingAtDSM = 1,
        PendingAtSM = 2,
        PendingAtPM = 4,
        PendingAtBUH = 5,
        PendingAtTH = 6,
        PendingAtTD = 7,
        RejectByDSM = 8,
        RejectBySM = 9,
        RejectByPM = 10,
        RejectByBUH = 11,
        RejectByTH = 12,
        RejectByTD = 13,
        Approved = 3,
        Skip = 14,
        Unassigned = 15,
        Rejected = 16
    }

    public enum enDASStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
    public enum enDASFilter
    {
        ShowAllDas = 1,
        SinlgleTeamDas = 2,
        MultiTeamDas = 3
    }
    public enum enPaymentMode
    {
        Online,
        Cheque
    }
    
    public enum enStatusList
    {
        PendingAtMyTerritories =1,
        Approved=2,
        Rejected=3,
    }  
    public enum enConsentForm
    {
        uploadConsent =1,
        RefusualComments =2,
        DelegateThisTask =3
    }

    public enum enStatusCodes
    {
        Success = 200,
        BadRequest =400,
        Unauthorized = 401,
        NotFound = 404,
        InternalServerError = 500,
        NoContent = 204

    }

    public enum enApproverAuthority
    {
        spo,
        dsm,
        sm,
        pm,
        buh,
        th,
        td,
        sdsm,
        rsm,
        sgm,
        tsm,
        teamhead,
        teamdirector
    }

    public enum enConsent
    {
        refused = 0,
        recieved = 1
    }

    public enum enMonths
    {
        Jan = 1,
        February = 2,
        March = 3,
        April = 4,
        May = 5,
        June = 6,
        July = 7,
        August = 8,
        September = 9,
        October = 10,
        November = 11,
        December = 12,
    }

    public enum enUnderApprovalProcess
    {
        quotation = 1,
        showAll = 2,
        finalApprovedBy = 3,
        showAllApproved = 4,
        showRequestedAccountTitle = 5,
    }

    public enum enRoles
    {
        [Description("TSM")]
        SPO = 1,
        [Description("DSM")]
        DSM = 2,
        [Description("RSM")]
        SM = 3,
        [Description("PM")]
        PM = 4,
        [Description("BUH")]
        BUH = 5,
        [Description("Team Head")]
        TH = 6,
        [Description("Team Director")]
        TD = 7
    }

    public enum enRecordconsent
    {
        Supervisor = 1,
        Role = 2,
        Name = 3
    }

    public enum enBeneficiary
    {
        Doctor,
        Employee,
        VendorLocal,
        VendorHeadOffice
    }


    public enum enDAS_DD_PoliciesMasterTAB
    {
        EmailIntimationPolicy = 1,
        EscalationPolicy = 2,
        ConsentFormPolicy = 3,
        VendorQuotationPolicy = 4,
        ProofOfReceptPolicy = 5,
        RejectedDAS = 6,
        UnderperformingDASResponsibility = 7,
        CriteriaForDASSuccessful = 8,
        ApprovalAuthority = 9,
        Metrics = 10 , 
        AnnualBudgets = 11 ,
        ProjectCreationPolicy = 12,
        ChemistChangePolicy = 13
    }

    public enum enDAS_DD_DoctorRefusal
    {
        ProofOfReceipt = 1,
        DoctorConsent = 2,
    }
    public enum enDAS_DD_ClosingDAS
    {
        RunningDAS = 1,
        DASClosedAfterApproval = 2,
    }

    public enum enDAS_DD_DASVerification
    {
        Unverified = 1,
        Verified = 2,
        VerificationNotRequired = 3
    }

    public enum enDAS_DD_DoctorRefusalStatus {

        Approved = 1,
        PendingAtMyEnd = 2,
    }
    
    public enum enpendingPORTypes
    {
        SinglePORType = 1,
        MultiplePORType = 2
    }

    public enum enPORType
    {
        UploadPOR = 1,
        RefusedPOR = 2
    }

    public enum enGreaterLessType
    {
        GreaterThan = 1,
        LessThan = 2
    }

    public enum HonorariumAmount {
        Greater_than = 1,
        Less_than =2
    }

    public enum enNotificationLabel
    {
        NewProjectRequest = 1,
        NewMulti_TeamProjectRequest = 2,
        ProjectRequestUpdateForProjectApproval = 3,
        ProjectRequestUpdateForProjectRejection = 4,
        NewDASRequest = 5,
        DASRequestUpdateForInitiatorOnApproval = 6,
        DASRequestUpdateForInitiatorOnRejection = 7,
        DASRequestReceived = 8,
        ReviewRequiredforUnderperfomingDAS = 9,
        UnderperformingDASUpdate = 10,
        ConsentFormRequired = 11,
        ConsentFormhasbeenUploaded = 12,
        ConsentFormRefusedbyDoctor = 13,
        ConsentFormRefusalhasbeenAcknowledgment = 14,
        ConsentFormDelegated = 15,
        ProofofReceiptRequired = 16,
        ProofofReceiptUploaded = 17,
        ProofofReceiptRefusedbyDoctor = 18,
        ProofofReceiptDelegatedforDAS_DAS_ID = 19,
        UnderperformingAdded_single = 20,
        UnderperformingAdded_multiple = 21
    }

    public enum enDeviceType
    {
        Android = 1,
        IOS = 2,
    }

    public enum enCreationPolicy
    {
        ALL = 0,
        SPO = 1,
        DSM = 2,
        TSM = 3,
        RSM = 4,
        SM = 5,
    }

    public enum enDashboard
    {
        DAS = 1,
        Projects = 2,
        DASConsentForm = 3,
        DASProofOfReceipt = 4,
        DASUnderPerforming = 5
    }


    public enum enModules
    {
        Projects = 1,
        DAS = 2,
        ConsentForm = 3, 
        ProofOfReceipt = 4,
        UnderperformingDAS = 5
    }

    public enum enCountStatusListing
    {
        RequestAtMyEnd = 1,
        RequestInTerritory = 2,
        RequestApproved = 3,
        RequestTBD = 4,
    }

    public enum enDASProgress_Reports
    {
        OnTrack = 1,
        OffTrack = 2
    }
    public enum enDASOutcome_Reports
    {
        Successfull = 1,
        Failed = 2
    }
    public enum enDASStatus_Reports
    {
        Running = 1,
        Completed = 2,
        All = 3
    }
    public enum enEmail_Notifications
    {
        ProjectCreation = 1001,
        DASCreation = 1002,
        ProjectCreationFellowApprover = 1003,
        DASCreationFellowApprover = 1004,
        DASCreationPMOrHigherAuthority = 1005,
        ProjectApprovalDSM = 1006,
        ProjectReject = 1007,
        DASRejectHO = 1008,
        DASRejectFF = 1009,
        ProjectRejectHO = 1010,
        DASApprovalByFinalAuthority = 1011,
        EscalateRequest = 1012,
        ProductTransfer1 = 1013,
        ProductTransfer2 = 1014,
        ProductTransfer3 = 1015,
        QuotationUpload = 1016,
        QuotationIsUploaded = 1017,
        RequestToUploadConsent = 1018,
        ConsentUploaded = 1019,
        ConsentDelegate = 1020,
        ConsentRefusal = 1021,
        ConsentTitleOfAccount = 1022,
        RequestUploadedPOR = 1023,
        PORUploaded = 1024,
        PORRefusal = 1025,
        PORDelegate = 1026,
        PORinstallments = 1027,
        Underperforming = 1028,
        UnderperformingComment = 1029,
        DASVerification = 1030,
        ClosingApprovedDAS = 1031,
    }

    public enum enFormRedirections
    {
        DAS_Pending_Approval = 1,
        Upload_Consent = 2,
        Underperforming_DAS_Review = 3,
    }
    public enum enRequestForType
    {
        AtMyEnd = 1,
        ByTeam = 2,
    }

    public enum enApproverAuthority_wrt_roles
    {
        spo_tsm = 1,
        dsm = 2,
        sm,
        pm,
        buh,
        teamhead,
        teamdirector
    }
}
