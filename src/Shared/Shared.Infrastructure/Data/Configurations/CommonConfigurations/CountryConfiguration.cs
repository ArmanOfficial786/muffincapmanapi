using Microsoft.Extensions.Options;
using Shared.Application.Configuration;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    //private readonly AppConfig _config;
    //public CountryConfiguration(IOptions<AppConfig> options)
    //{
    //    _config = options.Value;
    //}
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries", Schemas.Common);

        List<Country>? countriesToSeed = JsonFileReader<Country>.Read("../Shared/Shared.Application/SeedData/Data/countries.json");

        if (countriesToSeed != null)
        {
            builder.HasData(countriesToSeed);
        }
    }
}
