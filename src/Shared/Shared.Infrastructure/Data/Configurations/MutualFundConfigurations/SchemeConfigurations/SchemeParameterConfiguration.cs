namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.SchemeConfigurations;
internal class SchemeParameterConfiguration : IEntityTypeConfiguration<SchemeParameter>
{
    public void Configure(EntityTypeBuilder<SchemeParameter> builder)
    {
        _ = builder.ToTable("scheme_parameters", Schemas.MutualFund);
    }
}
