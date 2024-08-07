namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class BankConfiguration : IEntityTypeConfiguration<Bank>
{

    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        _ = builder.ToTable("banks", Schemas.Common);
    }
}
