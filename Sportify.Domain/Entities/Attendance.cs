namespace Sportify.Domain.Entities
{
    public class Attendance
    {
        public int Id { get; set; }

        public int ClassId { get; set; }
        public ClassEntity? Class { get; set; }

        public int StudentId { get; set; }
        public User? Student { get; set; }

        public DateTime DateUtc { get; set; }

        public bool Present { get; set; } = true;
    }
}
