namespace Sportify.WebMVC.Models.Helpers
{
    public class UserDetailResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string FullName { get; set; } = "";
        public int? ClassId { get; set; }
    }
}
