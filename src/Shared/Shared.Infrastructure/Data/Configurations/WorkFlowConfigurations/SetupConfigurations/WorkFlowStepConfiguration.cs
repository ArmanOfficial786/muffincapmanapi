using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class WorkFlowStepConfiguration : IEntityTypeConfiguration<WorkFlowStep>
{
    public void Configure(EntityTypeBuilder<WorkFlowStep> builder)
    {
        builder.ToTable("steps", Schemas.WorkFlow);
        builder.HasMany(x => x.Actions).WithOne().HasForeignKey("StepId");

    }
}
