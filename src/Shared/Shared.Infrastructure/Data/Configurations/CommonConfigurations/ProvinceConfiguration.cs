namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class ProvinceConfiguration : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    {
        builder.ToTable("provinces", Schemas.Common);
        List<Province>? provincesToSeed = JsonFileReader<Province>.Read(AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/provinces.json");

        if (provincesToSeed != null)
        {
            builder.HasData(provincesToSeed);
        }
    }
}
