using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.MatchDate).IsRequired();
            builder.Property(m => m.Opponent).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Score).HasMaxLength(10);
            builder.Property(m => m.Team).IsRequired().HasMaxLength(50);
        }
    }
}
