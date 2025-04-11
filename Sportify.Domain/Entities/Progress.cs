using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Progress
    {
        public int Id { get; set; }
        public int UserId { get; set; }  // FK -> User
        public DateTime Date { get; set; }

        public int HeightCm { get; set; }
        public int WeightKg { get; set; }
        public double Bmi { get; set; }

        public int WingspanCm { get; set; }
        public int JumpHorizontalCm { get; set; }
        public int JumpVerticalCm { get; set; }
        public int SitReachCm { get; set; }

        public double Speed20mSec { get; set; }

        // Navigation
        public User? User { get; set; }
    }
}
