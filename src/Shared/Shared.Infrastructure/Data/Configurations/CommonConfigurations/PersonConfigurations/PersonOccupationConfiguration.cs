namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonOccupationConfiguration : IEntityTypeConfiguration<PersonOccupation>
{
    public void Configure(EntityTypeBuilder<PersonOccupation> builder)
    {
        builder.ToTable("person_occupations", Schemas.Common);
        builder.Property(i => i.AnnualIncome).HasPrecision(18, 2); 
    }
}
