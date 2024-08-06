namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPParametersConfiguration : IEntityTypeConfiguration<CustomerSIPParameter>
{
    public void Configure(EntityTypeBuilder<CustomerSIPParameter> builder)
    {
        _ = builder.ToTable("scheme_customer_sip_parameters", Schemas.OpenEnd);

    }
}
