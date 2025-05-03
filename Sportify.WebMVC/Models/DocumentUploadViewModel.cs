using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Sportify.WebMVC.Models
{
    public class DocumentUploadViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Kullanıcı ID")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Dosya (PDF/Döküman)")]
        public IFormFile File { get; set; } = null!;

        public string? ExistingFileName { get; set; }
        public string? ExistingFilePath { get; set; }
    }
}
