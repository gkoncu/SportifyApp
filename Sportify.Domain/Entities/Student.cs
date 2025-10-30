using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sportify.Domain.Entities
{
    public sealed class Student
    {
        public int Id { get; set; }

        public string AspNetUserId { get; set; } = null!;

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";

        public string FullName { get; private set; } = "";

        public DateTime? DateOfBirth { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? Age { get; private set; }

        public string? Tckn { get; set; }
        public string? Branch { get; set; }
        public string? Team { get; set; }

        public int? ClassId { get; set; }
        public ClassEntity? Class { get; set; }
        public bool IsActive { get; set; } = true;

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? FatherName { get; set; }
        public string? FatherEmail { get; set; }
        public string? FatherPhone { get; set; }
        public string? MotherName { get; set; }
        public string? MotherEmail { get; set; }
        public string? MotherPhone { get; set; }

        public DateTime? RegistrationDate { get; set; }
        public bool IsApproved { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Progress> ProgressList { get; set; } = new List<Progress>();

        [NotMapped] public string? Username { get; set; }
        [NotMapped] public string? Email { get; set; }
        [NotMapped] public string? Role { get; set; }

    }
}
