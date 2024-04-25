namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.SchemeConfigurations;
internal class SchemeParameterConfiguration : IEntityTypeConfiguration<Scheme>
{
    public void Configure(EntityTypeBuilder<Scheme> builder)
    {
        builder.ToTable("scheme_parameters", Schemas.MutualFund);
    }
}
