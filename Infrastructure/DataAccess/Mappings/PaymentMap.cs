using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Domain;

namespace Payments.Infrastructure.DataAccess.Mappings
{
    public class PaymentMap : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.TransactionId)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.PaidAt)
                .IsRequired();

            builder.HasIndex(p => p.TransactionId)
                .IsUnique();
        }
    }
}
