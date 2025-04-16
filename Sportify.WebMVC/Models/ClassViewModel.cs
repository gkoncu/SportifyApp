namespace Sportify.WebMVC.Models;

public class ClassViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid? CoachId { get; set; }

    public Guid? TeacherId { get; set; }

    public DateTime? CreatedAt { get; set; }
}

