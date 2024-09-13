namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class SchemeCustomerConfiguration : IEntityTypeConfiguration<SchemeCustomer>
{
    public void Configure(EntityTypeBuilder<SchemeCustomer> builder)
    {
        _ = builder.ToTable("scheme_customers", Schemas.OpenEnd);
        _ = builder.Property(i => i.TotalUnits).HasPrecision(18, 2);

        _ = builder.HasMany(c => c.CustomerSIPs)
            .WithOne(sip => sip.SchemeCustomer)
            .IsRequired()
            .HasForeignKey("SchemeCustomerId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
