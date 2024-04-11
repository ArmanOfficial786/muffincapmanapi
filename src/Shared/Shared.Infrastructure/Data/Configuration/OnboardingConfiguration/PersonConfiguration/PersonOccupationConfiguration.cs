using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonOccupationConfiguration : IEntityTypeConfiguration<DirtyPersonOccupation>
{
    public void Configure(EntityTypeBuilder<DirtyPersonOccupation> builder)
    {
        builder.ToTable("person_occupations", Schemas.Onboarding);
    }
}
