namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;

internal class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        _ = builder.ToTable("districts", Schemas.Common);
        var districtsToSeed = JsonFileReader<District>.Read(
            AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/districts.json"
        );

        if (districtsToSeed != null)
        {
            _ = builder.HasData(districtsToSeed);
        }
    }
}
