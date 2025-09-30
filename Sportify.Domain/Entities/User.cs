using System;
using System.Collections.Generic;

namespace Sportify.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PasswordHash { get; set; }
        public string Role { get; set; } = "user";

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string FullName { get; private set; } = null!;

        public int StudentAge { get; set; }
        public string? Team { get; set; }
        public string? StudentPhotoPath { get; set; }

        public int? ClassId { get; set; }
        public ClassEntity? Class { get; set; }

        public string? FatherName { get; set; }
        public string? FatherEmail { get; set; }
        public string? FatherPhone { get; set; }
        public string? MotherName { get; set; }
        public string? MotherEmail { get; set; }
        public string? MotherPhone { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }

        public DateTime? RegistrationDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public bool PaymentCompleted { get; set; } = false;

        public bool IsApproved { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public List<Document> Documents { get; set; } = new();
        public List<Progress> ProgressList { get; set; } = new();
    }
}
