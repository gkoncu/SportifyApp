using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> b)
    {
        b.ToTable("Attendances");

        b.HasKey(x => x.Id);

        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.Note).HasMaxLength(256);

        b.Property(x => x.EventDateUtcSnapshot);
        b.Property(x => x.ClassIdSnapshot);

        b.Property(x => x.RowVersion)
         .IsRowVersion()
         .IsConcurrencyToken();

        b.HasOne(x => x.Event)
         .WithMany(e => e.Attendances)
         .HasForeignKey(x => x.EventId)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.Student)
         .WithMany()
         .HasForeignKey(x => x.StudentId)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => new { x.EventId, x.StudentId })
         .IsUnique()
         .HasFilter("[EventId] IS NOT NULL");

        b.HasIndex(x => x.EventId);
        b.HasIndex(x => new { x.StudentId, x.RecordedAt });
    }
}
