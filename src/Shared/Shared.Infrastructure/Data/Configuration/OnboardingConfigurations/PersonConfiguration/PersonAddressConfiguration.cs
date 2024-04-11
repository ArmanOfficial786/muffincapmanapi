using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonAddressConfiguration : IEntityTypeConfiguration<DirtyPersonAddress>
{
    public void Configure(EntityTypeBuilder<DirtyPersonAddress> builder)
    {
        builder.ToTable("person_addresses", Schemas.Onboarding);
    }
}
