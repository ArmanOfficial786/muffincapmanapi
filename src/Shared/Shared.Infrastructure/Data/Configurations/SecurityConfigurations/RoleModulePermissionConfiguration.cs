namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class RoleModulePermissionConfiguration : IEntityTypeConfiguration<RoleModulePermission>
{
    public void Configure(EntityTypeBuilder<RoleModulePermission> builder)
    {
        _ = builder.ToTable("role_module_permissions", Schemas.Security);
        _ = builder
            .HasKey(m => new
            {
                m.RoleId,
                m.ModulePermissionId,
            });
    }
}
