namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.CustomerConfigurations;
internal class SchemeCustomerUnitsConfiguration : IEntityTypeConfiguration<SchemeCustomerUnits>
{
    public void Configure(EntityTypeBuilder<SchemeCustomerUnits> builder)
    {
        builder.ToTable("scheme_customer_units", Schemas.MutualFund);
    }
}
