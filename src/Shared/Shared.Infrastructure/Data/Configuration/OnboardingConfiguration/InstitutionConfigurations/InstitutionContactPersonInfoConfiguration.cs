using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.InstitutionEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionContactPersonInfoConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactInfoPerson>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactInfoPerson> builder)
    {
        builder.ToTable("dirtyInstitutionContactPersonInfo", Schemas.Onboarding);
    }
}
