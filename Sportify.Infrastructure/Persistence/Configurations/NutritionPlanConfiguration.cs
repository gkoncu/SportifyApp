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
    public class NutritionPlanConfiguration : IEntityTypeConfiguration<NutritionPlan>
    {
        public void Configure(EntityTypeBuilder<NutritionPlan> builder)
        {
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Team).IsRequired().HasMaxLength(50);
            builder.Property(n => n.FilePath).IsRequired().HasMaxLength(255);
            builder.Property(n => n.StartDate).IsRequired();
            builder.Property(n => n.EndDate).IsRequired();
        }
    }
}
