using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Security.Domain.Entities;

namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class UserModulePermissionConfiguration : IEntityTypeConfiguration<UserModulePermission>
{
    public void Configure(EntityTypeBuilder<UserModulePermission> builder)
    {
        builder
            .HasKey(m => new
            {
                m.UserId,
                m.ModulePermissionId,
            });
    }
}
