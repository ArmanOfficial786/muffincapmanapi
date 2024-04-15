namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactConfiguration : IEntityTypeConfiguration<DirtyInstitutionContact>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContact> builder)
    {
        builder.ToTable("institution_contacts", Schemas.Onboarding);
       
        builder.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey("CountryId");
    }
}
