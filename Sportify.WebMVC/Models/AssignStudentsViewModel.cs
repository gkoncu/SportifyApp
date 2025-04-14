namespace Sportify.WebMVC.Models
{
    public class AssignStudentsViewModel
    {
        public int ClassId { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public List<UserSelectionItem> AvailableStudents { get; set; } = new();

        public List<Guid> SelectedStudentIds { get; set; } = new();
    }

    public class UserSelectionItem
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}
