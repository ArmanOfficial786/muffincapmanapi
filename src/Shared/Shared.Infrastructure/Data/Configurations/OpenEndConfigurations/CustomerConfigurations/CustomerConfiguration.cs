namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers", Schemas.OpenEnd);
        builder.HasOne(x => x.Company)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Schemes)
            .WithOne()
            .IsRequired()
            .HasForeignKey("CustomerId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
