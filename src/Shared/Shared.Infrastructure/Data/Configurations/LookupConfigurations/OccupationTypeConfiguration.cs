namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class OccupationTypeConfiguration : IEntityTypeConfiguration<OccupationType>
{
    public void Configure(EntityTypeBuilder<OccupationType> builder)
    {
        _ = builder.ToTable("occupation_types", Schemas.Lookup);
        _ = builder.HasKey(x => x.Id);
    }
}
