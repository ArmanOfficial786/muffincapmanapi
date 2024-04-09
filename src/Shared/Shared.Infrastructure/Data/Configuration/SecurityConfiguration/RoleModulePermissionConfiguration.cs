namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class RoleModulePermissionConfiguration : IEntityTypeConfiguration<RoleModulePermission>
{
    public void Configure(EntityTypeBuilder<RoleModulePermission> builder)
    {
        builder
            .HasKey(m => new
            {
                m.RoleId,
                m.ModulePermissionId,
            });
    }
}
