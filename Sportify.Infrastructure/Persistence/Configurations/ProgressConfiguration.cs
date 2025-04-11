using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class ProgressConfiguration : IEntityTypeConfiguration<Progress>
{
    public void Configure(EntityTypeBuilder<Progress> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.HeightCm).IsRequired();
        builder.Property(p => p.WeightKg).IsRequired();
        builder.Property(p => p.Bmi).IsRequired();
        builder.Property(p => p.Date).IsRequired();

        builder.HasOne(p => p.User)
               .WithMany(u => u.ProgressList)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
