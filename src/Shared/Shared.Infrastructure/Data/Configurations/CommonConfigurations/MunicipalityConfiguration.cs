namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class MunicipalityConfiguration : IEntityTypeConfiguration<Municipality>
{
    public void Configure(EntityTypeBuilder<Municipality> builder)
    {
        builder.ToTable("municipalities", Schemas.Common);
        List<Municipality>? municipalitiesToSeed = JsonFileReader<Municipality>.Read("../Shared/Shared.Application/SeedData/Data/Common/municipalities.json");

        if (municipalitiesToSeed != null)
        {
            builder.HasData(municipalitiesToSeed);
        }
    }
}
