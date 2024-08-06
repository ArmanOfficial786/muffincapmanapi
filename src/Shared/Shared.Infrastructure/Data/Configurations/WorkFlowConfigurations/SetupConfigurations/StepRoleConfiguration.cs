using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class StepRoleConfiguration : IEntityTypeConfiguration<StepRole>
{
    public void Configure(EntityTypeBuilder<StepRole> builder)
    {
        _ = builder.ToTable("role_steps", Schemas.WorkFlow);
    }
}
