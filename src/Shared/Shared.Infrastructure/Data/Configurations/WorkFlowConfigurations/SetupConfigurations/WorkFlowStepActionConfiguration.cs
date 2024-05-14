using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class WorkFlowStepActionConfiguration : IEntityTypeConfiguration<WorkFlowStepAction>
{
    public void Configure(EntityTypeBuilder<WorkFlowStepAction> builder)
    {
        builder.ToTable("step_actions", Schemas.WorkFlow);
        builder.HasOne(x => x.NextStep).WithMany().HasForeignKey("NextStepId");
    }
}
