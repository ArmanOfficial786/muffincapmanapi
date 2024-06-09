namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionDetailConfiguration : IEntityTypeConfiguration<UnitTransactionDetail>
{
    public void Configure(EntityTypeBuilder<UnitTransactionDetail> builder)
    {
        builder.ToTable("scheme_unit_transaction_details", Schemas.OpenEnd);

        builder.Property(x => x.Unit).HasPrecision(18, 2);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
