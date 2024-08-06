namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.AgentConfigurations;
internal class SchemeAgentConfiguration : IEntityTypeConfiguration<SchemeAgent>
{
    public void Configure(EntityTypeBuilder<SchemeAgent> builder)
    {
        _ = builder.ToTable("scheme_agents", Schemas.MutualFund);
    }
}
