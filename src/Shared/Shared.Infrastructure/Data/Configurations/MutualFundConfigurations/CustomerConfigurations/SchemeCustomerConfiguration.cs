

namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.CustomerConfigurations;
internal class SchemeCustomerConfiguration : IEntityTypeConfiguration<SchemeCustomer>
{
    public void Configure(EntityTypeBuilder<SchemeCustomer> builder)
    {
        builder.ToTable("scheme_customers", Schemas.MutualFund);
     
    }
}
