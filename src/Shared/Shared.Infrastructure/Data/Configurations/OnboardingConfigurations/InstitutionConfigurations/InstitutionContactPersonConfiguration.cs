namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactPersonConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactPerson>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactPerson> builder)
    {
        builder.ToTable("institution_contact_person", Schemas.Onboarding);
        builder.HasOne(x => x.Person)
           .WithMany()
           .HasForeignKey(x => x.PersonId)
           .IsRequired();
        builder.HasKey(x => new { x.InstitutionId, x.PersonId }); 
        

    }
}
