public class FormField
{
    public int Id { get; set; }
    public int? FieldId { get; set; }  // FieldId should be of type int
    public int?  FormId { get; set; } 

    // Navigation Properties
    public Form? Form { get; set; } = null!;
    public Field? Field { get; set; } = null!;
}