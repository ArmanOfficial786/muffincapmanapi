using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Domain.Entities.CommonEntities;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class BankConfiguration:IEntityTypeConfiguration<Bank>
{

    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable("banks", Schemas.Common);
    }
}
