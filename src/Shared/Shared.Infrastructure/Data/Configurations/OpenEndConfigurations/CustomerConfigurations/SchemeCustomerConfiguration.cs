namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class SchemeCustomerConfiguration : IEntityTypeConfiguration<SchemeCustomer>
{
    public void Configure(EntityTypeBuilder<SchemeCustomer> builder)
    {
        builder.ToTable("scheme_customers", Schemas.OpenEnd);
        builder.Property(i => i.TotalUnits).HasPrecision(18, 2); 

        builder.HasMany(c => c.CustomerSIPs)
            .WithOne()
            .IsRequired()
            .HasForeignKey("SchemeCustomerId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
