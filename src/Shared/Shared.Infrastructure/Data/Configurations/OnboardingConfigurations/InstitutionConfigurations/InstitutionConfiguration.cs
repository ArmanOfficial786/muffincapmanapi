namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<DirtyInstitution>
{

    public void Configure(EntityTypeBuilder<DirtyInstitution> builder)
    {
        builder.ToTable("institutions", Schemas.Onboarding);
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey(x => x.CountryId)
            .IsRequired(); 

        builder.HasOne(x => x.Muncipality)
            .WithMany()
            .HasForeignKey(x => x.MuncipalityId);

        builder.HasOne(x => x.Province)
            .WithMany()
            .HasForeignKey(x => x.ProvinceId);

    }
}
