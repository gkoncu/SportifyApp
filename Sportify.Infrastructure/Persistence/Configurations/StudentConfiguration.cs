using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.AspNetUserId)
                .IsRequired()
                .HasMaxLength(64);

            b.Property(x => x.FirstName).HasMaxLength(100);
            b.Property(x => x.LastName).HasMaxLength(100);

            b.Property(x => x.FullName)
             .HasMaxLength(201)
             .ValueGeneratedOnAddOrUpdate()
             .HasComputedColumnSql(
                "LTRIM(RTRIM(COALESCE([FirstName],'') + CASE WHEN LEN(COALESCE([LastName],''))>0 THEN ' ' + [LastName] ELSE '' END))",
                stored: true);

            b.Property(x => x.Age)
             .ValueGeneratedOnAddOrUpdate()
             .HasComputedColumnSql(@"
CASE 
  WHEN [DateOfBirth] IS NULL THEN NULL
  ELSE DATEDIFF(year, [DateOfBirth], GETUTCDATE())
       - CASE WHEN DATEADD(year, DATEDIFF(year, [DateOfBirth], GETUTCDATE()), [DateOfBirth]) > GETUTCDATE() THEN 1 ELSE 0 END
END", stored: true);

            b.Property(x => x.Tckn).HasMaxLength(11);
            b.Property(x => x.Branch).HasMaxLength(100);
            b.Property(x => x.Team).HasMaxLength(100);

            b.HasOne(x => x.Class)
             .WithMany(c => c.Students)
             .HasForeignKey(x => x.ClassId)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.ClassId);
            b.HasIndex(x => x.AspNetUserId).IsUnique();
        }
    }
}
