namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPIntervalConfiguration : IEntityTypeConfiguration<CustomerSIPInterval>
{
    public void Configure(EntityTypeBuilder<CustomerSIPInterval> builder)
    {
        _ = builder.ToTable("sip_intervals", Schemas.OpenEnd);

        _ = builder
            .HasOne(x => x.TransactionDetail)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
