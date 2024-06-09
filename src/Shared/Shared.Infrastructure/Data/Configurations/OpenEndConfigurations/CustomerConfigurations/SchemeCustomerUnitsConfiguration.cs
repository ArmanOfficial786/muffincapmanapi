
namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class SchemeCustomerUnitsConfiguration : IEntityTypeConfiguration<SchemeCustomerUnits>
{
    public void Configure(EntityTypeBuilder<SchemeCustomerUnits> builder)
    {
        builder.ToTable("scheme_customer_units", Schemas.OpenEnd);
        builder.Property(x => x.UnitsPurchased).HasPrecision(18, 2);
        builder.Property(x => x.AvailableUnits).HasPrecision(18, 2);
        builder.Property(x => x.PurchaseAmount).HasPrecision(18, 2);
    }
}
