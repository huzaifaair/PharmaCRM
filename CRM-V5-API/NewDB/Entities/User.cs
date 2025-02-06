namespace CRM_V5_API.NewDB.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
        public ICollection<FormSubmissionData> FormSubmissionData { get; set; } = new List<FormSubmissionData>();


    }
}
