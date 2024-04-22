namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonContactConfiguration : IEntityTypeConfiguration<PersonContact>
{
    public void Configure(EntityTypeBuilder<PersonContact> builder)
    {
        builder.ToTable("person_contacts", Schemas.Common); 
        //builder.HasKey(x => x.PersonContactId);
        builder.HasOne(x => x.Country)
         .WithMany()
         .HasForeignKey("CountryId")
         .IsRequired();

    }
}
