
namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.SchemeConfigurations;
internal class SchemeChargeConfiguration : IEntityTypeConfiguration<SchemeCharge>
{
    public void Configure(EntityTypeBuilder<SchemeCharge> builder)
    {
        builder.ToTable("scheme_customers", Schemas.MutualFund);
    }
}
