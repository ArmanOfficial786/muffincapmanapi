namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactConfiguration : IEntityTypeConfiguration<DirtyInstitutionContact>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContact> builder)
    {
        builder.ToTable("institution_contacts", Schemas.Onboarding);
        builder.HasKey(x => x.InstitutionId)
            .HasName("pk_institution");
        builder.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey(x => x.CountryId);
    }
}
