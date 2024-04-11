using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<DirtyPersonRelative>
{
    public void Configure(EntityTypeBuilder<DirtyPersonRelative> builder)
    {
        builder.ToTable("person_relatives", Schemas.Onboarding);
    }
}
