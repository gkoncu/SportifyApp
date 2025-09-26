using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class EventAttendanceConfiguration : IEntityTypeConfiguration<EventAttendance>
{
    public void Configure(EntityTypeBuilder<EventAttendance> b)
    {
        b.ToTable("EventAttendances");

        b.HasKey(x => new { x.EventId, x.StudentId });

        b.Property(x => x.Status)
         .HasConversion<byte>();

        b.Property(x => x.Note).HasMaxLength(256);

        b.HasOne(x => x.Event)
         .WithMany(e => e.Attendances)
         .HasForeignKey(x => x.EventId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne(x => x.Student)
         .WithMany()
         .HasForeignKey(x => x.StudentId)
         .OnDelete(DeleteBehavior.NoAction);
    }
}
