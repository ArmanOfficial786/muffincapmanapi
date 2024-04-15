using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonAddressConfiguration : IEntityTypeConfiguration<DirtyPersonAddress>
{
    public void Configure(EntityTypeBuilder<DirtyPersonAddress> builder)
    {
        builder.ToTable("person_addresses", Schemas.Onboarding);

        builder.HasKey(x=>x.PersonId);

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
