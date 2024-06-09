


namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionPaymentConfiguration : IEntityTypeConfiguration<UnitTransactionPayment>
{
    public void Configure(EntityTypeBuilder<UnitTransactionPayment> builder)
    {
        builder.ToTable("scheme_unit_transaction_payment", Schemas.OpenEnd);

        builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
