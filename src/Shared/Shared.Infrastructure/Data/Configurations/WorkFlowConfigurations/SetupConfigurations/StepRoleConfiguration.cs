using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Workflow.Domain.Entities.Setup;

namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.SetupConfigurations;
internal class StepRoleConfiguration :IEntityTypeConfiguration<StepRole>
{
    public void Configure(EntityTypeBuilder<StepRole> builder)
{
    builder.ToTable("role_steps", Schemas.WorkFlow);

}
}
