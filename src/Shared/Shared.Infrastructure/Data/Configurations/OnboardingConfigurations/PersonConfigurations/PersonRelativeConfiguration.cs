namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<DirtyPersonRelative>
{
    public void Configure(EntityTypeBuilder<DirtyPersonRelative> builder)
    {
        _ = builder.ToTable("person_relatives", Schemas.Onboarding);
        _ = builder.HasOne(x => x.RelationType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne(x => x.Relative)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

    }
}
