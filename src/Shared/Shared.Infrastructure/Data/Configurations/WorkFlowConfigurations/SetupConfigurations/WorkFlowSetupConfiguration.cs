

using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class WorkFlowSetupConfiguration : IEntityTypeConfiguration<WorkFlowSetup>
{
    public void Configure(EntityTypeBuilder<WorkFlowSetup> builder)
    {
        _ = builder.ToTable("setups", Schemas.WorkFlow);

    }
}
