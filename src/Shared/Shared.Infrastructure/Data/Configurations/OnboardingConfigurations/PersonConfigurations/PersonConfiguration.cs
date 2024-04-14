using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<DirtyPerson>
{
    public void Configure(EntityTypeBuilder<DirtyPerson> builder)
    {
        builder.ToTable("persons", Schemas.Onboarding); 
        builder.HasKey(x => x.Id);
        builder.HasMany(e => e.ContactInfos)
            .WithOne(e => e.Person)
            .HasForeignKey(e => e.Person.Id)
            .IsRequired();
        builder.HasMany(x => x.BankAccounts)
            .WithOne(y => y.Person)
            .HasForeignKey(x => x.Person.Id)
            .IsRequired();
        builder.HasMany(x => x.Relatives)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.Person.Id)
            .IsRequired();
        builder.HasMany(x => x.Addresses)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.Person.Id)
            .IsRequired();
        builder.HasMany(x => x.Occupations)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.Person.Id)
            .IsRequired();
    }
}
