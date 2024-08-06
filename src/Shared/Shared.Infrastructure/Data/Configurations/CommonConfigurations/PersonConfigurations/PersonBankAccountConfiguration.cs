namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;

internal class PersonBankAccountConfiguration : IEntityTypeConfiguration<PersonBankAccount>
{
    public void Configure(EntityTypeBuilder<PersonBankAccount> builder)
    {
        _ = builder.ToTable("person_bank_accounts", Schemas.Common);
        //builder.HasKey(x => x.PersonContactId);

    }
}
