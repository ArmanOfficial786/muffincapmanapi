namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<InstitutionDocument>
{
    public void Configure(EntityTypeBuilder<InstitutionDocument> builder)
    {
        _ = builder.ToTable("institution_documents", Schemas.Common);
        _ = builder.HasOne(x => x.DocumentType)
           .WithMany()
           .OnDelete(DeleteBehavior.Restrict);
    }
}
