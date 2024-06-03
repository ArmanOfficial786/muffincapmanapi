using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class StepUserConfiguration : IEntityTypeConfiguration<StepUser>
{
    public void Configure(EntityTypeBuilder<StepUser> builder)
    {
        builder.ToTable("user_steps", Schemas.WorkFlow);

    }
}
