namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles", Schemas.Security);

        builder
            .HasMany(u => u.UserRoles)
            .WithOne()
            .HasForeignKey("user_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
