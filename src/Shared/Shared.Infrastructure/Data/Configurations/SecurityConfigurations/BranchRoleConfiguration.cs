namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class BranchRoleConfiguration : IEntityTypeConfiguration<BranchRole>
{
    public void Configure(EntityTypeBuilder<BranchRole> builder)
    {
        builder.ToTable("branch_roles", Schemas.Security);
    }
}
