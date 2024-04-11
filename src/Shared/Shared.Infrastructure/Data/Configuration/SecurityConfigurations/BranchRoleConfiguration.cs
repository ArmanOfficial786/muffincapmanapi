namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class BranchRoleConfiguration : IEntityTypeConfiguration<BranchRole>
{
    public void Configure(EntityTypeBuilder<BranchRole> builder)
    {
        builder.ToTable("branch_roles", Schemas.Security);
    }
}
