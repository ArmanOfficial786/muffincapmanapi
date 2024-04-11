namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class BranchUserConfiguration : IEntityTypeConfiguration<BranchUser>
{
    public void Configure(EntityTypeBuilder<BranchUser> builder)
    {
        builder.ToTable("branch_users", Schemas.Security);
    }
}
