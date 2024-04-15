
namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class RelationTypeConfiguration : IEntityTypeConfiguration<RelationType>
{
    public void Configure(EntityTypeBuilder<RelationType> builder)
    {
        builder.ToTable("relation_types", Schemas.Lookup);
        builder.HasKey(x => x.Id);
    }
}
