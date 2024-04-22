namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionContactPersonConfiguration : IEntityTypeConfiguration<InstitutionContactPerson>
{
    public void Configure(EntityTypeBuilder<InstitutionContactPerson> builder)
    {
        builder.ToTable("institution_contact_persons", Schemas.Common);
        builder.HasOne(x => x.Person)
           .WithMany()
           .HasForeignKey("PersonId")
           .IsRequired();
    }
}
