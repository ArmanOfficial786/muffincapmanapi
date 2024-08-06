namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonAddressConfiguration : IEntityTypeConfiguration<PersonAddress>
{
    public void Configure(EntityTypeBuilder<PersonAddress> builder)
    {
        _ = builder.ToTable("person_addresses", Schemas.Common);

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
