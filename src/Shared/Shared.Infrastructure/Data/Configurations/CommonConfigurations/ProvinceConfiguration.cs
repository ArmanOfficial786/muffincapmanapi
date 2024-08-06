namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class ProvinceConfiguration : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    {
        _ = builder.ToTable("provinces", Schemas.Common);
        var provincesToSeed = JsonFileReader<Province>.Read(AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/provinces.json");

        if (provincesToSeed != null)
        {
            _ = builder.HasData(provincesToSeed);
        }
    }
}
