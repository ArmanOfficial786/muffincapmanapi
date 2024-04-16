using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<DirtyPersonRelative>
{
    public void Configure(EntityTypeBuilder<DirtyPersonRelative> builder)
    {
        builder.ToTable("person_relatives", Schemas.Onboarding); 
        builder.HasOne(x=>x.RelationType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x=>x.RelativePerson)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

    }
}
