using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class WorkFlowStepConfiguration : IEntityTypeConfiguration<WorkFlowStep>
{
    public void Configure(EntityTypeBuilder<WorkFlowStep> builder)
    {
        _ = builder.ToTable("steps", Schemas.WorkFlow);
        _ = builder.HasMany(x => x.Actions).WithOne().HasForeignKey("StepId");

        _ = builder.HasMany(x => x.Users).WithOne(x => x.Step).HasForeignKey("StepId");
        _ = builder.HasMany(x => x.Roles).WithOne(x => x.Step).HasForeignKey("StepId");
    }
}
