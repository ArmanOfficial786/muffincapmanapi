namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<DirtyInstitution>
{

    public void Configure(EntityTypeBuilder<DirtyInstitution> builder)
    {
        builder.ToTable("institutions", Schemas.Onboarding);
        builder.HasMany(e => e.InstitutionAddresses)
           .WithOne()
           .HasForeignKey("InstitutionId")
           .IsRequired();
        builder.HasMany(x => x.InstitutionContacts)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        builder.HasMany(x => x.InstitutionContactPersons)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        builder.HasMany(x => x.InstitutionDocuments)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();  
    }
}
