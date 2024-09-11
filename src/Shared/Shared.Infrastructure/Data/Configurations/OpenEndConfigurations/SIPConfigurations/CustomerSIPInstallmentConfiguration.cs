namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class CustomerSIPInstallmentConfiguration : IEntityTypeConfiguration<CustomerSIPInstallment>
{
    public void Configure(EntityTypeBuilder<CustomerSIPInstallment> builder)
    {
        _ = builder.ToTable("sip_installments", Schemas.OpenEnd);

        _ = builder
            .HasOne(x => x.TransactionDetail)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
