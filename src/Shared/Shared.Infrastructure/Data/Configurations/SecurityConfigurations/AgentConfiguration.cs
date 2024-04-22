namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("agents", Schemas.Security);
    }
}
