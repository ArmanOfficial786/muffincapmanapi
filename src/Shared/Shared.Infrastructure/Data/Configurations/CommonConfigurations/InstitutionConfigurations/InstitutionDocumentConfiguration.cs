namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<InstitutionDocument>
{
    public void Configure(EntityTypeBuilder<InstitutionDocument> builder)
    {
        builder.ToTable("institution_documents", Schemas.Common);
        builder.HasOne(x => x.DocumentType)
           .WithMany()
           .OnDelete(DeleteBehavior.Restrict);
    }
}
