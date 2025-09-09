namespace Sportify.WebMVC.Models
{

        public sealed class UserProfileVm
        {
            public string UserId { get; set; } = "";
            public string? Username { get; set; }
            public string Role { get; set; } = "";
            public string? Message { get; set; }
        }

        public sealed class DashboardIndexVm
        {
            public UserProfileVm? Profile { get; set; }
            public List<ClassViewModel> Classes { get; set; } = new();
        }

}
