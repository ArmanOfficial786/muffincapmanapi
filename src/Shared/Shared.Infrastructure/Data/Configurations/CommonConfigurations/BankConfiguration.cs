namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class BankConfiguration : IEntityTypeConfiguration<Bank>
{

    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable("banks", Schemas.Common);
    }
}
