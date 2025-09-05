using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Configurations
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> b)
        {
            b.HasKey(x => x.Id);

            b.HasIndex(x => new { x.ClassId, x.StudentId, x.DateUtc }).IsUnique();

            b.HasOne(x => x.Class)
             .WithMany()
             .HasForeignKey(x => x.ClassId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Student)
             .WithMany()
             .HasForeignKey(x => x.StudentId)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
