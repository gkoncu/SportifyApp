using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "user";

        public string StudentName { get; set; } = null!;
        public int StudentAge { get; set; }
        public string Team { get; set; } = null!;
        public string? StudentPhotoPath { get; set; }
        public int? ClassId { get; set; }

        public string FatherName { get; set; } = null!;
        public string FatherEmail { get; set; } = null!;
        public string FatherPhone { get; set; } = null!;
        public string MotherName { get; set; } = null!;
        public string MotherEmail { get; set; } = null!;
        public string MotherPhone { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;

        public DateTime? RegistrationDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public bool PaymentCompleted { get; set; } = false;

        public bool IsApproved { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public List<Document> Documents { get; set; } = new();
        public List<Progress> ProgressList { get; set; } = new();
        public ClassEntity? Class { get; set; }
    }
}
