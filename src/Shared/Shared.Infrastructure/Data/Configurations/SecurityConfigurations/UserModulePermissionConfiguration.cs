namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserModulePermissionConfiguration : IEntityTypeConfiguration<UserModulePermission>
{
    public void Configure(EntityTypeBuilder<UserModulePermission> builder)
    {
        builder.ToTable("user_module_permissions", Schemas.Security);
        builder
            .HasKey(m => new
            {
                m.UserId,
                m.ModulePermissionId,
            });
    }
}
