namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches", Schemas.Security);
    }
}
