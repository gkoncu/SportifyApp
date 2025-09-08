using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;


namespace Sportify.Infrastructure.Persistence.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> b)
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            b.Property(x => x.DateUtc).IsRequired();
            b.Property(x => x.Description).HasMaxLength(500);
            //b.HasOne<User>.WithMany().HasForeignKey(x => x.StudentId);
        }
    }
}
