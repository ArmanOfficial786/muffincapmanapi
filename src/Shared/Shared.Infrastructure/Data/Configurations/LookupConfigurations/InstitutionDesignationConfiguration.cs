using Shared.Domain.Entities.LookupEntities;

namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class InstitutionDesignationConfiguration : IEntityTypeConfiguration<InstitutionDesignation>
{
    public void Configure(EntityTypeBuilder<InstitutionDesignation> builder)
    {
        builder.ToTable("institution_designations", Schemas.Lookup);
    }
}
