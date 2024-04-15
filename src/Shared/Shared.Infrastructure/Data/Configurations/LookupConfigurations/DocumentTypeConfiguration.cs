
namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        builder.ToTable("document_types", Schemas.Lookup);
        builder.HasKey(x => x.Id);
    }
}
