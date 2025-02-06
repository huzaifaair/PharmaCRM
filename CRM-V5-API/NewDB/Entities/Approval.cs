using static CRM_V5_API.Controllers.Security.SecurityController;
using System.ComponentModel.DataAnnotations;

namespace CRM_V5_API.NewDB.Entities
{
    public class Approval
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string? FormSubmissionId { get; set; } // Foreign Key

        public string? UserIdAssignedTo { get; set; }  // Foreign Key
        public virtual User? AssignedTo { get; set; }  // Navigation Property

        public string? UserIdAssignedBy { get; set; }  // Foreign Key
        public virtual User? AssignedBy { get; set; }  // Navigation Property

        public bool? IsApproved { get; set; }

    }
}
