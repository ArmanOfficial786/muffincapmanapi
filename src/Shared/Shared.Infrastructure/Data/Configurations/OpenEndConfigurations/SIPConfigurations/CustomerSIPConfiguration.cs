
namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPConfiguration : IEntityTypeConfiguration<CustomerSIP>
{
    public void Configure(EntityTypeBuilder<CustomerSIP> builder)
    {
        builder.ToTable("scheme_customers_sip", Schemas.OpenEnd);

    }
}
