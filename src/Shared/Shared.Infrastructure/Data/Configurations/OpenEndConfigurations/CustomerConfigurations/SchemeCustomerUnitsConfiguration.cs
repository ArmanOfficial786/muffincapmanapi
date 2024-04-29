
namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class SchemeCustomerUnitsConfiguration : IEntityTypeConfiguration<SchemeCustomerUnits>
{
    public void Configure(EntityTypeBuilder<SchemeCustomerUnits> builder)
    {
        builder.ToTable("scheme_customer_units", Schemas.MutualFund);
    }
}
