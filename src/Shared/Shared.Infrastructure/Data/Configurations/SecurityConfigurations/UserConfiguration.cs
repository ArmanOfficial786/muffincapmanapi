namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        _ = builder.ToTable("users", Schemas.Security);

        _ = builder
            .HasOne(u => u.EntryBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        _ = builder
            .HasMany(u => u.UserRoles)
            .WithOne()
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        _ = builder
            .HasMany(u => u.UserStatuses)
            .WithOne()
            .HasForeignKey("UserId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
