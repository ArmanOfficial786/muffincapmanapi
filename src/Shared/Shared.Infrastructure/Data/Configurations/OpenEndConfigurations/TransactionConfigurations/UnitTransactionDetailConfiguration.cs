namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionDetailConfiguration : IEntityTypeConfiguration<UnitTransactionDetail>
{
    public void Configure(EntityTypeBuilder<UnitTransactionDetail> builder)
    {
        builder.ToTable("scheme_unit_transaction_details", Schemas.MutualFund);
    }
}
