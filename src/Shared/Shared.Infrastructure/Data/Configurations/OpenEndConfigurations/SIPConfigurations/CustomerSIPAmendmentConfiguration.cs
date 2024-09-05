namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;

internal class CustomerSIPAmendmentConfiguration : IEntityTypeConfiguration<CustomerSIPAmendment>
{
    public void Configure(EntityTypeBuilder<CustomerSIPAmendment> builder)
    {
        _ = builder.ToTable("sip_amendments", Schemas.OpenEnd);

        _ = builder.Property(sip => sip.Amount).HasPrecision(18, 2);
    }
}
