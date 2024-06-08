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
    }
}


