namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class AgentRoleConfiguration : IEntityTypeConfiguration<AgentRole>
{
    public void Configure(EntityTypeBuilder<AgentRole> builder)
    {
        builder.ToTable("agent_roles", Schemas.Security);
    }
}
