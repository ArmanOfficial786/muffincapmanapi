namespace Shared.Infrastructure.Data.Configuration.LookupConfiguration;
public class OccupationTypeConfiguration : IEntityTypeConfiguration<OccupationType>
{
    public void Configure(EntityTypeBuilder<OccupationType> builder)
    {
        builder.ToTable("occupation_types", Schemas.Lookup);
    }
}
