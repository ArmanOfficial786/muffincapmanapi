namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionConfiguration : IEntityTypeConfiguration<UnitTransaction>
{
    public void Configure(EntityTypeBuilder<UnitTransaction> builder)
    {
        builder.ToTable("scheme_unit_transactions", Schemas.MutualFund);
    }
}
