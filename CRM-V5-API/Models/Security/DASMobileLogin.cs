namespace CRM_V5_API.Models.Security
{
    public class DASMobileLogin
    {
        public string UserId { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public int EmployeeId { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }        
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationId { get; set; }
        public string Designation { get; set; }
        public string City { get; set; }
        public DateTime LastCLosingMonth { get; set; }
        public string ErrorMessage { get; set; }
        public string FCMToken { get; set; }
        public string DelFlag { get; set; }
        public int AuditTrailId { get; set; }
        public List<FormAttributes> formAttributes { get; set; }
    }
    public class FormAttributes
    {
        public string UserId {get; set;}
        public string Ccode {get; set;}
        public string FormId {get; set;}
        public string Module {get; set;}
        public string Description {get; set;}
        public bool AddMode {get; set;}
        public bool EditMode {get; set;}
        public bool DeleteMode {get; set;}
        public bool ViewMode {get; set;}
        public string Exception_Message { get; set; }

    }
}


