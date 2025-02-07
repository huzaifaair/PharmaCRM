namespace CRM_V5_API.NewDB.Entities
{
    public class FieldOption
    {
        public int Id { get; set; }
        public string? Name { get; set; } = string.Empty;

        // Foreign Key
        public int? FieldId { get; set; }

        // Navigation Property
        public Field? Field { get; set; } = null!;
    }
}
