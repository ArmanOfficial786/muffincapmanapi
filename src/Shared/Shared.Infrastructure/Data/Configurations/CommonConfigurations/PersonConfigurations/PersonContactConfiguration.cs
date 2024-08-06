namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonContactConfiguration : IEntityTypeConfiguration<PersonContact>
{
    public void Configure(EntityTypeBuilder<PersonContact> builder)
    {
        _ = builder.ToTable("person_contacts", Schemas.Common);
        //builder.HasKey(x => x.PersonContactId);
        _ = builder.HasOne(x => x.Country)
         .WithMany()
         .HasForeignKey("CountryId")
         .IsRequired();

    }
}
