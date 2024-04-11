namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class UserStatusConfiguration : IEntityTypeConfiguration<UserStatus>
{
    public void Configure(EntityTypeBuilder<UserStatus> builder)
    {
        builder.ToTable("user_statuses", Schemas.Security);
    }
}
