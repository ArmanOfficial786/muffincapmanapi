using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPIntervalConfiguration : IEntityTypeConfiguration<CustomerSIPInterval>
{
    public void Configure(EntityTypeBuilder<CustomerSIPInterval> builder)
    {
        builder.ToTable("scheme_customer_sips_intervals", Schemas.OpenEnd);

        builder
            .HasOne(x => x.TransactionDetail)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.ReceivedAmount).HasPrecision(18, 2);
    }
}
