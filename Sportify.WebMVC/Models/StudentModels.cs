using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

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

    public sealed class CreateStudentVm
    {
        // Identity
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, Phone]
        public string PhoneNumber { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        [Required, Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = "";

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Range(1, 100)]
        public int StudentAge { get; set; } = 15;

        public string? Team { get; set; }

        [Required]
        public string Address { get; set; } = "";

        public string? FatherName { get; set; }
        [Phone] public string? FatherPhone { get; set; }
        [EmailAddress] public string? FatherEmail { get; set; }

        public string? MotherName { get; set; }
        [Phone] public string? MotherPhone { get; set; }
        [EmailAddress] public string? MotherEmail { get; set; }

        [Required]
        public int? SelectedClassId { get; set; }
        public List<SelectListItem> ClassOptions { get; set; } = new();
    }
}
