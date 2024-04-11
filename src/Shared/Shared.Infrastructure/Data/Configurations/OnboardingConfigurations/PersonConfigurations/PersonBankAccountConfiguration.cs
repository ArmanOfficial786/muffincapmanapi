using Common.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonBankAccountConfiguration : IEntityTypeConfiguration<DirtyPersonBankAccount>
{
    public void Configure(EntityTypeBuilder<DirtyPersonBankAccount> builder)
    {
        builder.ToTable("person_bank_accounts", Schemas.Onboarding);
    }
}
