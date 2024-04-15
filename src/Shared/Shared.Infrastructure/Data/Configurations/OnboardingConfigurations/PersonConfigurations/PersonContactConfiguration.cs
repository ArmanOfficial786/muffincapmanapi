
namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonContactConfiguration : IEntityTypeConfiguration<DirtyPersonContact>
{
    public void Configure(EntityTypeBuilder<DirtyPersonContact> builder)
    {
        builder.ToTable("person_contacts", Schemas.Onboarding);
        builder.HasKey(x => new{ x.PersonContactId, x.PersonId});
        //builder.HasKey(x => x.PersonContactId);
        builder.HasOne(x => x.Country)
         .WithMany()
         .HasForeignKey(x => x.CountryId)
         .IsRequired();

    }
}
