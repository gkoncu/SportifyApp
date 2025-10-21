using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> b)
        {
            b.ToTable("Students");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedOnAdd();

            b.Property(x => x.AspNetUserId).HasMaxLength(450).IsRequired();
            b.HasIndex(x => x.AspNetUserId).IsUnique();

            b.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            b.Property(x => x.LastName).HasMaxLength(100).IsRequired();

            b.Property(x => x.FullName)
             .HasMaxLength(201)
             .ValueGeneratedOnAddOrUpdate()
             .HasComputedColumnSql("[FirstName] + ' ' + [LastName]", stored: true);

            b.Property(x => x.DateOfBirth).HasColumnType("date");

            b.Property(x => x.Age)
             .HasComputedColumnSql(@"
CASE 
  WHEN [DateOfBirth] IS NULL THEN NULL
  ELSE 
    DATEDIFF(YEAR, [DateOfBirth], GETDATE())
    - CASE 
        WHEN (MONTH(GETDATE())*100 + DAY(GETDATE())) 
             < (MONTH([DateOfBirth])*100 + DAY([DateOfBirth])) 
        THEN 1 ELSE 0 
      END
END
", stored: false)
             .ValueGeneratedOnAddOrUpdate();

            b.Property(x => x.Tckn).HasMaxLength(11);
            b.HasIndex(x => x.Tckn).IsUnique().HasFilter("[Tckn] IS NOT NULL");

            b.Property(x => x.Branch).HasMaxLength(40);
            b.Property(x => x.Team).HasMaxLength(80);

            b.HasIndex(x => x.ClassId);
            b.HasOne(x => x.Class)
             .WithMany()
             .HasForeignKey(x => x.ClassId)
             .OnDelete(DeleteBehavior.Restrict);

            b.Property(x => x.Phone).HasMaxLength(30);
            b.Property(x => x.Address).HasMaxLength(300);
            b.Property(x => x.FatherName).HasMaxLength(100);
            b.Property(x => x.MotherName).HasMaxLength(100);
            b.Property(x => x.FatherEmail).HasMaxLength(150);
            b.Property(x => x.MotherEmail).HasMaxLength(150);
            b.Property(x => x.FatherPhone).HasMaxLength(30);
            b.Property(x => x.MotherPhone).HasMaxLength(30);

            b.Property(x => x.IsActive).HasDefaultValue(true);
            b.Property(x => x.IsApproved).HasDefaultValue(false);
        }
    }
}
