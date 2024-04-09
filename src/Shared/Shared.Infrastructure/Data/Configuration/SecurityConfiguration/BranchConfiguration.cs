namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class BranchConfiguration :  IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches", Schemas.Security);
    }
}
