

namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.NavConfigurations;
internal class NavConfiguration : IEntityTypeConfiguration<Nav>
{
    public void Configure(EntityTypeBuilder<Nav> builder)
    {
        builder.ToTable("scheme_customers", Schemas.MutualFund);
    }
}
