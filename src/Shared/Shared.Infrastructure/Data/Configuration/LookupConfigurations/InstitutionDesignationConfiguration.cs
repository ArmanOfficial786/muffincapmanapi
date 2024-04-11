namespace Shared.Infrastructure.Data.Configuration.LookupConfiguration;
public class InstitutionDesignationConfiguration : IEntityTypeConfiguration<InstitutionDesignation>
{
    public void Configure(EntityTypeBuilder<InstitutionDesignation> builder)
    {
        builder.ToTable("institution_designations", Schemas.Lookup);
    }
}
