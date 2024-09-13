using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class WorkFlowStepActionConfiguration : IEntityTypeConfiguration<WorkFlowStepAction>
{
    public void Configure(EntityTypeBuilder<WorkFlowStepAction> builder)
    {
        _ = builder.ToTable("step_actions", Schemas.WorkFlow);
        _ = builder.HasOne(x => x.NextStep).WithMany().HasForeignKey("NextStepId");
    }
}
