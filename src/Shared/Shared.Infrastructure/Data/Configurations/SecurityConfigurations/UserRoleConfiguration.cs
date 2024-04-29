namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles", Schemas.Security);

        builder
            .HasOne(ur => ur.EntryBy)
            .WithMany()
            .HasForeignKey("entry_by_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
