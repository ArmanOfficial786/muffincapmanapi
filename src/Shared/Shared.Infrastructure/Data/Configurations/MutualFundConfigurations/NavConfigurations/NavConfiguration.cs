namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.NavConfigurations;
internal class NavConfiguration : IEntityTypeConfiguration<Nav>
{
    public void Configure(EntityTypeBuilder<Nav> builder)
    {
        builder.ToTable("scheme_navs", Schemas.MutualFund);
        builder.HasIndex(nav => nav.NavDate);

        builder.Property(x => x.NavValue).HasPrecision(18, 2);
    }
}
