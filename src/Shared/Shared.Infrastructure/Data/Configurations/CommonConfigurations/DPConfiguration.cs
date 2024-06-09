namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
public class DPConfiguration : IEntityTypeConfiguration<DP>
{
    public void Configure(EntityTypeBuilder<DP> builder)
    {
        builder.ToTable("dps", Schemas.Common);

        var dpsToSeed = JsonFileReader<DP>.Read(AppDomain.CurrentDomain.BaseDirectory + "/SeedData/Data/Common/dps.json");

        if (dpsToSeed != null)
        {
            builder.HasData(dpsToSeed);
        }
    }
}
