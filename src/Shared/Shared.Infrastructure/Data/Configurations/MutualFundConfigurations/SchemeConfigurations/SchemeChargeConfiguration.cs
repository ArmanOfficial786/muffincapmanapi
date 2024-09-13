
namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.SchemeConfigurations;
internal class SchemeChargeConfiguration : IEntityTypeConfiguration<SchemeCharge>
{
    public void Configure(EntityTypeBuilder<SchemeCharge> builder)
    {
        _ = builder.ToTable("scheme_charges", Schemas.MutualFund);

        _ = builder.Property(x => x.Rate).HasPrecision(18, 2);
        _ = builder.Property(x => x.RangeFrom).HasPrecision(18, 2);
        _ = builder.Property(x => x.RangeTo).HasPrecision(18, 2);
    }
}
