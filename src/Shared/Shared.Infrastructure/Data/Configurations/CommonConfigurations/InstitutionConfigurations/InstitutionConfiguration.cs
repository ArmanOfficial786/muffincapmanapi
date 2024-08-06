namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{

    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        _ = builder.ToTable("institutions", Schemas.Common);
        _ = builder.HasMany(e => e.InstitutionAddresses)
           .WithOne()
           .HasForeignKey("InstitutionId")
           .IsRequired();
        _ = builder.HasMany(x => x.InstitutionContacts)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        _ = builder.HasMany(x => x.InstitutionContactPersons)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        _ = builder.HasMany(x => x.InstitutionDocuments)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        _ = builder.HasIndex(x => x.Boid)
            .IsUnique();
        _ = builder.HasIndex(x => x.Pan)
            .IsUnique();
    }
}
