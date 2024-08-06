namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserStatusConfiguration : IEntityTypeConfiguration<UserStatus>
{
    public void Configure(EntityTypeBuilder<UserStatus> builder)
    {
        _ = builder.ToTable("user_statuses", Schemas.Security);
    }
}
