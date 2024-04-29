namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles", Schemas.Security);
    }
}
