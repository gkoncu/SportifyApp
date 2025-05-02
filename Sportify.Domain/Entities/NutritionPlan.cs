using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities;

public class NutritionPlan
{
    public int Id { get; set; }
    public string Team { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}


