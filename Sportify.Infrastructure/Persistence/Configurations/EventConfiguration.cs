using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> b)
        {
            b.ToTable("Events");

            b.HasKey(x => x.Id);

            b.Property(x => x.Type)
             .HasConversion<byte>()
             .IsRequired();

            b.Property(x => x.StartAt)
             .HasColumnType("datetime2")
             .IsRequired();

            b.Property(x => x.EndAt)
             .HasColumnType("datetime2");

            b.Property(x => x.CreatedAt)
             .HasColumnType("datetime2")
             .HasDefaultValueSql("GETUTCDATE()");

            b.Property(x => x.Title).HasMaxLength(200);
            b.Property(x => x.Description).HasMaxLength(1000);
            b.Property(x => x.Notes).HasMaxLength(1000);

            b.Property(x => x.IsMandatory).HasDefaultValue(false);
            b.Property(x => x.IsActive).HasDefaultValue(true);

            b.HasIndex(x => x.StartAt);
            b.HasIndex(x => x.ClassId);
            b.HasIndex(x => new { x.ClassId, x.StartAt });

            b.HasOne(x => x.Class)
             .WithMany()
             .HasForeignKey(x => x.ClassId)
             .OnDelete(DeleteBehavior.Restrict)
             .HasConstraintName("FK_Events_Classes_ClassId");

        }
    }
}
