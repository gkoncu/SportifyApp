namespace Sportify.WebMVC.Models
{
    public class AssignStudentsApiResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<UserSelectionItem> Students { get; set; } = new();
    }
}
