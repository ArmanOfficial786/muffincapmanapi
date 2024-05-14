

using Workflow.Domain.Entities.Request;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.RequestConfigurations;
internal class ModuleRequestConfiguration : IEntityTypeConfiguration<ModuleRequest>
{
    public void Configure(EntityTypeBuilder<ModuleRequest> builder)
    {
        builder.ToTable("module_requests", Schemas.WorkFlow);

    }
}
