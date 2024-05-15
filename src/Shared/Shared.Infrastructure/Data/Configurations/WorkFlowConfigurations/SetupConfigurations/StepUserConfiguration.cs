using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class StepUserConfiguration : IEntityTypeConfiguration<StepUser>
{
    public void Configure(EntityTypeBuilder<StepUser> builder)
    {
        builder.ToTable("user_steps", Schemas.WorkFlow);

    }
}
