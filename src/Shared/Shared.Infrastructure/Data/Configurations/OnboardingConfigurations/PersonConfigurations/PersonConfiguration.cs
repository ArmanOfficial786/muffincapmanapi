using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<DirtyPerson>
{
    public void Configure(EntityTypeBuilder<DirtyPerson> builder)
    {
        builder.ToTable("persons", Schemas.Onboarding); 
        builder.HasKey(x => x.Id);
        //builder.HasIndex(x=>x.Boid)
        //    .IsUnique();
        builder.HasMany(e => e.ContactInfos)
            .WithOne(e => e.Person)
            .HasForeignKey(x=>x.PersonId)
            .IsRequired();
        builder.HasMany(x => x.BankAccounts)
            .WithOne(y => y.Person)
            .HasForeignKey(x => x.PersonId)
            .IsRequired();
        builder.HasMany(x => x.Relatives)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.PersonId)
            .IsRequired();
        builder.HasMany(x => x.Addresses)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.PersonId)
            .IsRequired();
        builder.HasMany(x => x.Occupations)
            .WithOne(x => x.Person)
            .HasForeignKey(x => x.PersonId)
            .IsRequired();
    }
}
