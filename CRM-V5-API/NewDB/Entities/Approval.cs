using System.ComponentModel.DataAnnotations;

namespace CRM_V5_API.NewDB.Entities
{
    public class Approval
    {
        [Key]
        public int Id { get; set; }

        public int? FormSubmissionId { get; set; } // Foreign Key

        public int? UserIdAssignedTo { get; set; }  // Foreign Key
        public virtual User? AssignedTo { get; set; }  // Navigation Property

        public int? UserIdAssignedBy { get; set; }  // Foreign Key
        public virtual User? AssignedBy { get; set; }  // Navigation Property

        public bool? IsApproved { get; set; }
    }
}
