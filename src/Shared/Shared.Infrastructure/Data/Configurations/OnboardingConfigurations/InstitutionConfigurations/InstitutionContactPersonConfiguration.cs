namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactPersonConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactPerson>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactPerson> builder)
    {
        _ = builder.ToTable("institution_contact_persons", Schemas.Onboarding);
        _ = builder.HasOne(x => x.Person)
           .WithMany()
           .HasForeignKey("PersonId")
           .IsRequired();
    }
}
