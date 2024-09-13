namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        _ = builder.ToTable("roles", Schemas.Security);
    }
}
