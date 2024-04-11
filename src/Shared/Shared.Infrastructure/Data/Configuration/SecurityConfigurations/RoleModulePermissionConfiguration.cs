namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class RoleModulePermissionConfiguration : IEntityTypeConfiguration<RoleModulePermission>
{
    public void Configure(EntityTypeBuilder<RoleModulePermission> builder)
    {
        builder.ToTable("role_module_permissions", Schemas.Security);
        builder
            .HasKey(m => new
            {
                m.RoleId,
                m.ModulePermissionId,
            });
    }
}
