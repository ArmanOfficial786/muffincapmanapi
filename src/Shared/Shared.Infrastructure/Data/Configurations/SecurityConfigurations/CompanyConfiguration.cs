namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies", Schemas.Security);
        //builder.HasMany(x => x.Agents)
        //    .WithOne()
        //    .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(c => c.RolesForAgent)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
