namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<PersonRelative>
{
    public void Configure(EntityTypeBuilder<PersonRelative> builder)
    {
        builder.ToTable("person_relatives", Schemas.Common);
        builder.HasOne(x => x.RelationType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Relative)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

    }
}
