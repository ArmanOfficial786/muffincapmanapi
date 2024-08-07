namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonOccupationConfiguration : IEntityTypeConfiguration<DirtyPersonOccupation>
{
    public void Configure(EntityTypeBuilder<DirtyPersonOccupation> builder)
    {
        _ = builder.ToTable("person_occupations", Schemas.Onboarding);
        _ = builder.Property(i => i.AnnualIncome).HasPrecision(18, 2);
    }
}
