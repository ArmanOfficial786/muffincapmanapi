namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonDocumentConfiguration : IEntityTypeConfiguration<PersonDocument>
{
    public void Configure(EntityTypeBuilder<PersonDocument> builder)
    {
        _ = builder.ToTable("person_documents", Schemas.Common);
        _ = builder.HasOne(x => x.DocumentType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
