namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", Schemas.Security);

        builder
            .HasOne(u => u.EntryBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(u => u.UserRoles)
            .WithOne()
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(u => u.UserStatuses)
            .WithOne()
            .HasForeignKey("UserId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
