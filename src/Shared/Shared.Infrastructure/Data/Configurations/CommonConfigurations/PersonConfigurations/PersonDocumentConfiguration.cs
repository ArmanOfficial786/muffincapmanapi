namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonDocumentConfiguration : IEntityTypeConfiguration<PersonDocument>
{
    public void Configure(EntityTypeBuilder<PersonDocument> builder)
    {
        builder.ToTable("person_documents", Schemas.Common);
        builder.HasOne(x => x.DocumentType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
