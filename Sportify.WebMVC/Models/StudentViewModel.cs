namespace Sportify.WebMVC.Models;

public sealed class StudentViewModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public DateTime? BirthDate { get; set; }
    public int? ClassId { get; set; }
}
