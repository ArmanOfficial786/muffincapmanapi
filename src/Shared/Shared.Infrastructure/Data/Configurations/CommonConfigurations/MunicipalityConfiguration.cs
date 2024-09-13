namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class MunicipalityConfiguration : IEntityTypeConfiguration<Municipality>
{
    public void Configure(EntityTypeBuilder<Municipality> builder)
    {
        _ = builder.ToTable("municipalities", Schemas.Common);
        var municipalitiesToSeed = JsonFileReader<Municipality>.Read(AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/municipalities.json");

        if (municipalitiesToSeed != null)
        {
            _ = builder.HasData(municipalitiesToSeed);
        }
    }
}
