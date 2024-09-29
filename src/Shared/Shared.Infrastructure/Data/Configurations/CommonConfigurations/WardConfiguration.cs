namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;

internal class WardConfiguration : IEntityTypeConfiguration<Ward>
{
    public void Configure(EntityTypeBuilder<Ward> builder)
    {
        _ = builder.ToTable("wards", Schemas.Common);
        var wardsToSeed = JsonFileReader<Ward>.Read(
            AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/wards.json"
        );

        if (wardsToSeed != null)
        {
            _ = builder.HasData(wardsToSeed);
        }
    }
}
