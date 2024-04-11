namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class BranchUserConfiguration : IEntityTypeConfiguration<BranchUser>
{
    public void Configure(EntityTypeBuilder<BranchUser> builder)
    {
        builder.ToTable("branch_users", Schemas.Security);
    }
}
