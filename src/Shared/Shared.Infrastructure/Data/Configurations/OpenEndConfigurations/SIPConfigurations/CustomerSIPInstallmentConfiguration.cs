namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;

internal class CustomerSIPInstallmentConfiguration : IEntityTypeConfiguration<SIPInstallment>
{
    public void Configure(EntityTypeBuilder<SIPInstallment> builder)
    {
        _ = builder.ToTable("sip_installments", Schemas.OpenEnd);

        _ = builder.HasOne(x => x.TransactionDetail).WithMany(td => td.Installments).OnDelete(DeleteBehavior.Restrict);

        _ = builder.HasOne(x => x.SIPAmendment).WithMany().OnDelete(DeleteBehavior.Restrict);

        _ = builder.Property(x => x.Amount).HasPrecision(18, 2);
    }
}
