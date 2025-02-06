namespace CRM_V5_API.NewDB.Dtos
{
    public class FormDto
    {
        public int Id { get; set; }  // Change this from string to int

        public string? FormName { get; set; }
        public string? Type { get; set; }
    }
}
