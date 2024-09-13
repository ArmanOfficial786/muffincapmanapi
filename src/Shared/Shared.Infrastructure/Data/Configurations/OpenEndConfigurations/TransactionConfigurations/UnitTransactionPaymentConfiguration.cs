


namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionPaymentConfiguration : IEntityTypeConfiguration<UnitTransactionPayment>
{
    public void Configure(EntityTypeBuilder<UnitTransactionPayment> builder)
    {
        _ = builder.ToTable("unit_transaction_payments", Schemas.OpenEnd);

        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
