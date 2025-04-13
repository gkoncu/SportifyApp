using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models
{
    public class LoginViewModel
    {
        [Required]
        public string EmailOrPhone { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public string? ReturnUrl { get; set; }
    }
}
