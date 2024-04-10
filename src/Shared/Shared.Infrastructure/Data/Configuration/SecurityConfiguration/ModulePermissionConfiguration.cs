namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class ModulePermissionConfiguration:IEntityTypeConfiguration<ModulePermission>
{
    public void Configure(EntityTypeBuilder<ModulePermission> builder)
    {
        builder.HasKey
            (x => new
            { x.Id,
                x.Permission,
            });
           
    }
}
