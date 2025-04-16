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

        // Kullanıcı bilgileri
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "user";

        // Sporcu bilgileri
        public string StudentName { get; set; } = null!;
        public int StudentAge { get; set; }
        public string Team { get; set; } = null!;
        public string? StudentPhotoPath { get; set; }
        public int? ClassId { get; set; } //fk

        // Veli bilgileri
        public string FatherName { get; set; } = null!;
        public string MotherName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;

        // Aidat takibi
        public DateTime? RegistrationDate { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public bool PaymentCompleted { get; set; } = false;

        // Onay durumu
        public bool IsApproved { get; set; } = false;

        // İlişkili veriler
        public List<Document> Documents { get; set; } = new();
        public List<Progress> ProgressList { get; set; } = new();
        public ClassEntity? Class { get; set; }
    }
}
