namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class InstitutionDesignationConfiguration : IEntityTypeConfiguration<InstitutionDesignation>
{
    public void Configure(EntityTypeBuilder<InstitutionDesignation> builder)
    {
        _ = builder.ToTable("institution_designations", Schemas.Lookup);
    }
}
