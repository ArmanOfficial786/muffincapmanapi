using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonDocumentConfiguration : IEntityTypeConfiguration<DirtyPersonDocument>
{
    public void Configure(EntityTypeBuilder<DirtyPersonDocument> builder)
    {
        builder.ToTable("person_documents", Schemas.Onboarding);
    }
}
