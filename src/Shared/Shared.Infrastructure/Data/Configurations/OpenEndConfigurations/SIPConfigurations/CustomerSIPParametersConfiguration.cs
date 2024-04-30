using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPParametersConfiguration : IEntityTypeConfiguration<CustomerSIPParameters>
{
    public void Configure(EntityTypeBuilder<CustomerSIPParameters> builder)
    {
        builder.ToTable("scheme_customers_sip_parameters", Schemas.OpenEnd);

    }
}
