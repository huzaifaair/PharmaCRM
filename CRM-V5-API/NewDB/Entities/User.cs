namespace CRM_V5_API.NewDB.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
        public ICollection<FormSubmissionData> FormSubmissionData { get; set; } = new List<FormSubmissionData>();
        public ICollection<Approval>? AssignedApprovals { get; set; } // Approvals assigned to this user
        public ICollection<Approval>? CreatedApprovals { get; set; }  // Approvals created by this user


    }
}
