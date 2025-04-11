using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.FileName).IsRequired().HasMaxLength(255);
        builder.Property(d => d.FileType).IsRequired().HasMaxLength(100);
        builder.Property(d => d.UploadDate).IsRequired();

        builder.HasOne(d => d.User)
               .WithMany(u => u.Documents)
               .HasForeignKey(d => d.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
