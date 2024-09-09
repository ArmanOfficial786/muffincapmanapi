namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.TransactionConfigurations;
internal class UnitTransactionConfiguration : IEntityTypeConfiguration<UnitTransaction>
{
    public void Configure(EntityTypeBuilder<UnitTransaction> builder)
    {
        _ = builder.ToTable("unit_transactions", Schemas.OpenEnd);
    }
}
