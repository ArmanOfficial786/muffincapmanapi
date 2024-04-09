
namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("agents", Schemas.Security);
    }
}
