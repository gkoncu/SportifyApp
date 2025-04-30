namespace Sportify.WebMVC.Models
{
    public class AssignStudentsViewModel
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;

        public List<UserSelectionItem> AllStudents { get; set; } = new();
        public List<int> AssignedStudentIds { get; set; } = new();

        public List<int> SelectedStudentIds { get; set; } = new();
    }

    public class UserSelectionItem
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}
