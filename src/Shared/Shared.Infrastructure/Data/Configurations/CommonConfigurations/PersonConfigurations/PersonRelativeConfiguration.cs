namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<PersonRelative>
{
    public void Configure(EntityTypeBuilder<PersonRelative> builder)
    {
        _ = builder.ToTable("person_relatives", Schemas.Common);
        _ = builder.HasOne(x => x.RelationType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne(x => x.Relative)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

    }
}
