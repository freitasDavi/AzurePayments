using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Domain;

namespace Payments.Infrastructure.DataAccess.Mappings
{
    public class InvoiceMap : BaseEntityMap<Invoice>
    {
        public override void Configure(EntityTypeBuilder<Invoice> builder)
        {
            base.Configure(builder);

            builder.ToTable("Invoices");

            builder.Property(i => i.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(i => i.DueDate)
                .IsRequired();

            builder.HasIndex(i => new { i.SubscriptionId, i.Status });

            /// Relationship with Payment 1:1 Optional
            builder.HasOne(i => i.Payment)
                .WithOne(p => p.Invoice)
                .HasForeignKey<Payment>(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
            
        }
    }
}
