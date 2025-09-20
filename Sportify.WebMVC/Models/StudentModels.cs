namespace Sportify.WebMVC.Models
{
    public sealed class StudentViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Phone { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? ClassId { get; set; }
    }

    public sealed class StudentListItemViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
    }

    public sealed class StudentMiniVm
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = "(Ad belirtilmemiş)";
        public string? Email { get; set; }
        public int? ClassId { get; set; }
    }
}
