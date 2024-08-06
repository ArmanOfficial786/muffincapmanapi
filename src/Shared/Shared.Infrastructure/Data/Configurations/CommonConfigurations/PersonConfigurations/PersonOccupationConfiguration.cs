namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonOccupationConfiguration : IEntityTypeConfiguration<PersonOccupation>
{
    public void Configure(EntityTypeBuilder<PersonOccupation> builder)
    {
        _ = builder.ToTable("person_occupations", Schemas.Common);
        _ = builder.Property(i => i.AnnualIncome).HasPrecision(18, 2);
    }
}
