namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class OccupationTypeConfiguration : IEntityTypeConfiguration<OccupationType>
{
    public void Configure(EntityTypeBuilder<OccupationType> builder)
    {
        builder.ToTable("occupation_types", Schemas.Lookup);
        builder.HasKey(x => x.Id);
    }
}
