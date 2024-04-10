using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Domain.Entities.InstitutionEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionDesignationConfiguration : IEntityTypeConfiguration<DirtyInstitutionDesignation>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionDesignation> builder)
    {
       builder.ToTable("dirtyInstitutionDesignation", Schemas.Onboarding);
    }
}
