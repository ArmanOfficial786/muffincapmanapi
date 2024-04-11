using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonContactConfiguration : IEntityTypeConfiguration<DirtyPersonContact>
{
    public void Configure(EntityTypeBuilder<DirtyPersonContact> builder)
    {
        builder.ToTable("person_contacts", Schemas.Onboarding);
    }
}
