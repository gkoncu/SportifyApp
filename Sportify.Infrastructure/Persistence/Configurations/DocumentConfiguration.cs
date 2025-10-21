using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Persistence.Configurations
{
    public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> b)
        {
            b.ToTable("Documents");
            b.HasKey(x => x.Id);

            b.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            b.Property(x => x.FileType).HasMaxLength(128);
            b.Property(x => x.FilePath).HasMaxLength(512);
            b.Property(x => x.Title).HasMaxLength(200);
            b.Property(x => x.Description).HasMaxLength(1000);

            b.Property(x => x.UploadDateUtc)
             .HasColumnType("datetime2")
             .HasDefaultValueSql("GETUTCDATE()")
             .IsRequired();

            b.HasIndex(x => x.StudentId);
            b.HasOne(x => x.Student)
             .WithMany(s => s.Documents)
             .HasForeignKey(x => x.StudentId)
             .OnDelete(DeleteBehavior.Restrict)
             .HasConstraintName("FK_Documents_Students_StudentId");

            b.HasIndex(x => x.UploadDateUtc);
        }
    }
}
