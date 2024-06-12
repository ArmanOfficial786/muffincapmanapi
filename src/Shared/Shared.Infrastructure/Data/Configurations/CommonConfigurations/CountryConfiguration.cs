namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{

    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries", Schemas.Common);


        var countriesToSeed = JsonFileReader<Country>.Read(AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/countries.json");

        if (countriesToSeed != null)
        {
            builder.HasData(countriesToSeed);
        }
    }
}
