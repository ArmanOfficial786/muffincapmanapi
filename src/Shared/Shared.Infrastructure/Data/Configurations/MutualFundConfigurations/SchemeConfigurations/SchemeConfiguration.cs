namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.SchemeConfigurations;
internal class SchemeConfiguration : IEntityTypeConfiguration<Scheme>
{
    public void Configure(EntityTypeBuilder<Scheme> builder)
    {
        builder.ToTable("schemes", Schemas.MutualFund);
        builder.HasMany(x => x.SchemeCharges).WithOne().OnDelete(deleteBehavior: DeleteBehavior.Restrict);
        builder.HasMany(x => x.SchemeNAVs).WithOne().OnDelete(deleteBehavior: DeleteBehavior.Restrict);
        builder.HasMany(x => x.SchemeParameters).WithOne(x => x.Scheme).OnDelete(deleteBehavior: DeleteBehavior.Restrict);

        builder.HasOne(x => x.Company).WithMany().OnDelete(deleteBehavior: DeleteBehavior.Restrict);
    }
}
