namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class RelationTypeConfiguration : IEntityTypeConfiguration<RelationType>
{
    public void Configure(EntityTypeBuilder<RelationType> builder)
    {
        _ = builder.ToTable("relation_types", Schemas.Lookup);
        _ = builder.HasKey(x => x.Id);
    }
}
