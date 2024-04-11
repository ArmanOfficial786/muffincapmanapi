namespace Shared.Infrastructure.Data.Configuration.LookupConfiguration;
public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        builder.ToTable("document_types", Schemas.Lookup);
    }
}
