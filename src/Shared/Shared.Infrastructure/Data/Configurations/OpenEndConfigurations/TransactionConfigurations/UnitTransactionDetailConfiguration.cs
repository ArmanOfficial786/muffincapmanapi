namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionDetailConfiguration : IEntityTypeConfiguration<UnitTransactionDetail>
{
    public void Configure(EntityTypeBuilder<UnitTransactionDetail> builder)
    {
        _ = builder.ToTable("scheme_unit_transaction_details", Schemas.OpenEnd);

        _ = builder.Property(x => x.Unit).HasPrecision(18, 2);
        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
