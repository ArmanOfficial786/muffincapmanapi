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
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();       
        builder.HasMany(x => x.Relatives)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Addresses)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Occupations)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Documents)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
