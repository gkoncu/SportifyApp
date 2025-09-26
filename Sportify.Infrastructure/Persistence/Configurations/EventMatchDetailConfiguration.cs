using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class EventMatchDetailConfiguration : IEntityTypeConfiguration<EventMatchDetail>
{
    public void Configure(EntityTypeBuilder<EventMatchDetail> b)
    {
        b.ToTable("EventMatchDetails");
        b.HasKey(x => x.EventId);

        b.Property(x => x.OpponentName).HasMaxLength(120);
        b.Property(x => x.VenueAddress).HasMaxLength(256);

        b.HasOne(x => x.Event)
         .WithOne(e => e.MatchDetail)
         .HasForeignKey<EventMatchDetail>(x => x.EventId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
