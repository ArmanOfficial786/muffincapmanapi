namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class SourceOfFundConfigurationL : IEntityTypeConfiguration<SourceOfFund>
{
    public void Configure(EntityTypeBuilder<SourceOfFund> builder)
    {
        builder.ToTable("source_of_fund", Schemas.Lookup);
    }
}
