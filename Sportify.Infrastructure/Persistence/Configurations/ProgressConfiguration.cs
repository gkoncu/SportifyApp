using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class ProgressConfiguration : IEntityTypeConfiguration<Progress>
    {
        public void Configure(EntityTypeBuilder<Progress> b)
        {
            b.ToTable("Progress");

            b.HasKey(p => p.Id);

            b.Property(p => p.HeightCm).IsRequired();
            b.Property(p => p.WeightKg).IsRequired();
            b.Property(p => p.Bmi).IsRequired();
            b.Property(p => p.Date).IsRequired();

            b.HasIndex(p => p.StudentId);
            b.HasOne(p => p.Student)
             .WithMany(s => s.ProgressList)
             .HasForeignKey(p => p.StudentId)
             .OnDelete(DeleteBehavior.Cascade)
             .HasConstraintName("FK_Progress_Students_StudentId");
        }
    }
}
