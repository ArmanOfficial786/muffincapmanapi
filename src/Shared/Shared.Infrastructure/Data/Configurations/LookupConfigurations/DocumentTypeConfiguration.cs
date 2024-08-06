namespace Shared.Infrastructure.Data.Configurations.LookupConfigurations;
public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        _ = builder.ToTable("document_types", Schemas.Lookup);
        _ = builder.HasKey(x => x.Id);
        //builder.HasOne(x => x.Company)
        //    .WithMany()
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}
