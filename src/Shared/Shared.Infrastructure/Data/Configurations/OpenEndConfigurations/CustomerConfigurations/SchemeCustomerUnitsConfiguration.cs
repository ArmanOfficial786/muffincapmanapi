
namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class SchemeCustomerUnitsConfiguration : IEntityTypeConfiguration<SchemeCustomerUnit>
{
    public void Configure(EntityTypeBuilder<SchemeCustomerUnit> builder)
    {
        _ = builder.ToTable("scheme_customer_units", Schemas.OpenEnd);
        _ = builder.Property(x => x.UnitsPurchased).HasPrecision(18, 2);
        _ = builder.Property(x => x.AvailableUnits).HasPrecision(18, 2);
        _ = builder.Property(x => x.PurchaseAmount).HasPrecision(18, 2);
    }
}
