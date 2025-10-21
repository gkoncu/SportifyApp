using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> b)
        {
            b.ToTable("EventAttendance");

            b.HasKey(x => new { x.EventId, x.StudentId });

            b.Property(x => x.Status)
             .HasConversion<byte>()
             .IsRequired();

            b.Property(x => x.Note).HasMaxLength(500);
            b.Property(x => x.RecordedBy).HasMaxLength(100);
            b.Property(x => x.RecordedAt).HasColumnType("datetime2");

            b.HasIndex(x => x.EventId);
            b.HasIndex(x => x.StudentId);

            b.HasOne(x => x.Event)
             .WithMany(e => e.Attendances)
             .HasForeignKey(x => x.EventId)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("FK_EventAttendance_Events_EventId");

            b.HasOne(x => x.Student)
             .WithMany(s => s.Attendances)
             .HasForeignKey(x => x.StudentId)
             .OnDelete(DeleteBehavior.Restrict)
             .HasConstraintName("FK_EventAttendance_Students_StudentId");
        }
    }
}
