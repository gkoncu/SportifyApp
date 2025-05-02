using System;
using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models;

public class NutritionPlanViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Team { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [Display(Name = "Dosya Adı")]
    public string FileName { get; set; } = string.Empty;

    [DataType(DataType.Date), Display(Name = "Başlangıç Tarihi")]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date), Display(Name = "Bitiş Tarihi")]
    public DateTime EndDate { get; set; }

    [DataType(DataType.DateTime), Display(Name = "Yükleme Tarihi")]
    public DateTime UploadedAt { get; set; }
}
