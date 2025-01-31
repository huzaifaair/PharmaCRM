
public class Field
{
 

    public int Id { get; set; }  // Change this from string to int
    public string FieldName { get; set; }

    // Navigation Properties
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
}