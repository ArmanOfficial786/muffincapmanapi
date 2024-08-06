
namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPConfiguration : IEntityTypeConfiguration<CustomerSIP>
{
    public void Configure(EntityTypeBuilder<CustomerSIP> builder)
    {
        _ = builder.ToTable("scheme_customer_sips", Schemas.OpenEnd);

        _ = builder.HasMany(c => c.Parameters)
            .WithOne()
            .IsRequired()
            .HasForeignKey("CustomerSipId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
