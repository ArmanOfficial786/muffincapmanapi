namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        _ = builder.ToTable("customers", Schemas.OpenEnd);
        _ = builder.HasOne(x => x.Company).WithMany().OnDelete(DeleteBehavior.Restrict);

        _ = builder
            .HasMany(c => c.Schemes)
            .WithOne(s => s.Customer)
            .IsRequired()
            .HasForeignKey("CustomerId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
