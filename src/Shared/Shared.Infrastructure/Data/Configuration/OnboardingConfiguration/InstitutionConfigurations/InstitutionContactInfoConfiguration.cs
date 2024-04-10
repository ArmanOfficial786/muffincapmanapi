using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.InstitutionEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionContactInfoConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactInfo>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactInfo> builder)
    {
        builder.ToTable("dirtyInstitutionContactInfo", Schemas.Onboarding);
    }
}
