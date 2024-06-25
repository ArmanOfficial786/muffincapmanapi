namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customer", Schemas.OpenEnd);
    }
}
