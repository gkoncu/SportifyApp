namespace Sportify.WebMVC.Models
{
    public class ProgressViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public double Bmi { get; set; }
        public double WingspanCm { get; set; }
        public double JumpHorizontalCm { get; set; }
        public double JumpVerticalCm { get; set; }
        public double SitReachCm { get; set; }
        public double Speed20mSec { get; set; }
    }
}
