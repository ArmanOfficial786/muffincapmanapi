namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ModulePermissionConfiguration : IEntityTypeConfiguration<ModulePermission>
{
    public void Configure(EntityTypeBuilder<ModulePermission> builder)
    {
        builder.ToTable("module_permissions", Schemas.Security);
        builder.HasKey
            (x => new
            {
                x.Id,
                x.Permission,
            });

    }
}
