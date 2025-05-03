using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Sportify.WebMVC.Models
{
    public class ProgressCreateEditViewModel
    {
        public int Id { get; set; }

        [Required, Display(Name = "Öğrenci")]
        public int UserId { get; set; }
        public List<SelectListItem> Students { get; set; } = new();

        [Required, DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required, Range(0, 300)]
        public double HeightCm { get; set; }

        [Required, Range(0, 300)]
        public double WeightKg { get; set; }

        [Required]
        public double Bmi { get; set; }

        [Required]
        public double WingspanCm { get; set; }

        [Required]
        public double JumpHorizontalCm { get; set; }

        [Required]
        public double JumpVerticalCm { get; set; }

        [Required]
        public double SitReachCm { get; set; }

        [Required]
        public double Speed20mSec { get; set; }
    }
}
