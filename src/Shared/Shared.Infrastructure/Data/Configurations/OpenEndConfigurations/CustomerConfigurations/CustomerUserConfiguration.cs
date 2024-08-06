namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.CustomerConfigurations;
internal class CustomerUserConfiguration : IEntityTypeConfiguration<CustomerUser>
{
    public void Configure(EntityTypeBuilder<CustomerUser> builder)
    {
        _ = builder.ToTable("customer_users", Schemas.OpenEnd);
    }
}
