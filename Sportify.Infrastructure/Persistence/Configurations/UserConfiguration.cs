using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> b)
        {
            b.ToTable("Users");
            b.HasKey(x => x.Id);

            b.Property(x => x.Username).IsRequired().HasMaxLength(100);
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
            b.Property(x => x.Role).IsRequired().HasMaxLength(30);

            b.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            b.Property(x => x.LastName).IsRequired().HasMaxLength(100);

            b.Property(x => x.FullName)
             .HasMaxLength(201)
             .ValueGeneratedOnAddOrUpdate()
             .HasComputedColumnSql("[FirstName] + ' ' + [LastName]", stored: true);

            b.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired(false);
            b.Property(x => x.Team).HasMaxLength(100).IsRequired(false);
            b.Property(x => x.StudentPhotoPath).HasMaxLength(256).IsRequired(false);

            b.Property(x => x.FatherName).HasMaxLength(120).IsRequired(false);
            b.Property(x => x.FatherEmail).HasMaxLength(200).IsRequired(false);
            b.Property(x => x.FatherPhone).HasMaxLength(50).IsRequired(false);

            b.Property(x => x.MotherName).HasMaxLength(120).IsRequired(false);
            b.Property(x => x.MotherEmail).HasMaxLength(200).IsRequired(false);
            b.Property(x => x.MotherPhone).HasMaxLength(50).IsRequired(false);

            b.Property(x => x.Phone).HasMaxLength(50).IsRequired(false);
            b.Property(x => x.Address).HasMaxLength(256).IsRequired(false);

            b.HasOne(x => x.Class)
             .WithMany(c => c.Students)
             .HasForeignKey(x => x.ClassId)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.Email).HasDatabaseName("IX_Users_Email");
            b.HasIndex(x => x.Username).HasDatabaseName("IX_Users_Username");
            b.HasIndex(x => new { x.IsActive, x.ClassId }).HasDatabaseName("IX_Users_IsActive_ClassId");
            b.HasIndex(x => x.FullName).HasDatabaseName("IX_Users_FullName");
        }
    }
}
