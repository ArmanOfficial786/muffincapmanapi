namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class RoleConfiguration:IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Role", Schemas.Security);
    }

}
