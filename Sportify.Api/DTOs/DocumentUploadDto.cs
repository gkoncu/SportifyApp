using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Sportify.Api.DTOs
{
    public class DocumentUploadDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;
    }
}
