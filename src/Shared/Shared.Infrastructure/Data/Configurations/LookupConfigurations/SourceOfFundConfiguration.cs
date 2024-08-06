namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class SourceOfFundConfiguration : IEntityTypeConfiguration<SourceOfFund>
{
    public void Configure(EntityTypeBuilder<SourceOfFund> builder)
    {
        _ = builder.ToTable("source_of_funds", Schemas.Lookup);
    }
}
