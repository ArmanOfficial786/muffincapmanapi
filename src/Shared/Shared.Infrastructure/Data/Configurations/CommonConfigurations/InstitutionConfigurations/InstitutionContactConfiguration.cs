namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionContactConfiguration : IEntityTypeConfiguration<InstitutionContact>
{
    public void Configure(EntityTypeBuilder<InstitutionContact> builder)
    {
        _ = builder.ToTable("institution_contacts", Schemas.Common);

        _ = builder.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey("CountryId");
    }
}
