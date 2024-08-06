namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonAddressConfiguration : IEntityTypeConfiguration<DirtyPersonAddress>
{
    public void Configure(EntityTypeBuilder<DirtyPersonAddress> builder)
    {
        _ = builder.ToTable("person_addresses", Schemas.Onboarding);

        _ = builder.HasOne(x => x.Country)
           .WithMany()
           .HasForeignKey(x => x.CountryId)
           .IsRequired();

        _ = builder.HasOne(x => x.Municipality)
            .WithMany()
            .HasForeignKey(x => x.MunicipalityId);

        _ = builder.HasOne(x => x.Province)
            .WithMany()
            .HasForeignKey(x => x.ProvinceId);

    }
}
