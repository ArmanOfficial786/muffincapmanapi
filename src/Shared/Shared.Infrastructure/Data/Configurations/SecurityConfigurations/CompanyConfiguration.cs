namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        _ = builder.ToTable("companies", Schemas.Security);
        //builder.HasMany(x => x.Agents)
        //    .WithOne()
        //    .OnDelete(DeleteBehavior.Restrict);

        _ = builder
            .HasMany(c => c.RolesForAgent)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
