using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Domain;

namespace Payments.Infrastructure.DataAccess.Mappings
{
    public class PlanMap : BaseEntityMap<Plan>
    {
        public override void Configure(EntityTypeBuilder<Plan> builder)
        {
            base.Configure(builder);

            builder.ToTable("Plans");

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.MonthlyPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.MaxUsers)
                .IsRequired();

            builder.Property(p => p.IsActive)
                .IsRequired();

            builder.HasIndex(p => p.Name).IsUnique();

            //builder.HasIndex(p => p.IsActive);
        }
    }
}
