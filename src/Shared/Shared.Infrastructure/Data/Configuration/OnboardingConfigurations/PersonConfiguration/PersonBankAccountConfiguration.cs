using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Domain.Entities.PersonEntities;
using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.PersonConfiguration;
internal class PersonBankAccountConfiguration : IEntityTypeConfiguration<DirtyPersonBankAccount>
{
    public void Configure(EntityTypeBuilder<DirtyPersonBankAccount> builder)
    {
        builder.ToTable("person_bank_accounts", Schemas.Onboarding);
    }
}
