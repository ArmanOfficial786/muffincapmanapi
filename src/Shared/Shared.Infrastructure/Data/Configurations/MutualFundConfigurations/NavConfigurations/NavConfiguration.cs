namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.NavConfigurations;
internal class NavConfiguration : IEntityTypeConfiguration<Nav>
{
    public void Configure(EntityTypeBuilder<Nav> builder)
    {
        _ = builder.ToTable("scheme_navs", Schemas.MutualFund);
        _ = builder.HasIndex(nav => nav.NavDate);

        _ = builder.Property(x => x.NavValue).HasPrecision(18, 2);
    }
}
