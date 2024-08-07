namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPIntervalConfiguration : IEntityTypeConfiguration<CustomerSIPInterval>
{
    public void Configure(EntityTypeBuilder<CustomerSIPInterval> builder)
    {
        _ = builder.ToTable("scheme_customer_sips_intervals", Schemas.OpenEnd);

        _ = builder
            .HasOne(x => x.TransactionDetail)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
        _ = builder.Property(x => x.ReceivedAmount).HasPrecision(18, 2);
    }
}
