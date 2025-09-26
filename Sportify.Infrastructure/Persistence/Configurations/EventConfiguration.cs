using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> b)
    {
        b.ToTable("Events");

        b.HasKey(x => x.Id);

        b.Property(x => x.Title).HasMaxLength(120);
        b.Property(x => x.Description).HasMaxLength(512);
        b.Property(x => x.Notes).HasMaxLength(512);

        b.HasOne(x => x.Class)
         .WithMany(c => c.Events)
         .HasForeignKey(x => x.ClassId)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasIndex(x => new { x.ClassId, x.StartAt });
        b.HasIndex(x => x.StartAt);
    }
}
