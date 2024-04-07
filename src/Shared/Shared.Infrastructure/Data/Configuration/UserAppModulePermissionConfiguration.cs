using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Security.Domain.Entities;

namespace Shared.Infrastructure.Data.Configuration;
public class UserAppModulePermissionConfiguration
{
    public void Configure(EntityTypeBuilder<UserAppModulePermission> builder)
    {
        builder.ToTable("user_app_module_permissions");
    }
}
