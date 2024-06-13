namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserStatusConfiguration : IEntityTypeConfiguration<UserStatus>
{
    public void Configure(EntityTypeBuilder<UserStatus> builder)
    {
        builder.ToTable("user_statuses", Schemas.Security);

        builder.HasOne(us => us.User)
            .WithMany(u => u.UserStatuses)
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
