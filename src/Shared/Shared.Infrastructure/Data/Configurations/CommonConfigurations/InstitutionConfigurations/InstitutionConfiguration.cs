namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{

    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        builder.ToTable("institutions", Schemas.Common);
        builder.HasMany(e => e.InstitutionAddresses)
           .WithOne()
           .HasForeignKey("InstitutionId")
           .IsRequired();
        builder.HasMany(x => x.InstitutionContacts)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        builder.HasMany(x => x.InstitutionContactPersons)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        builder.HasMany(x => x.InstitutionDocuments)
            .WithOne()
            .HasForeignKey("InstitutionId")
            .IsRequired();
        builder.HasIndex(x => x.Boid)
            .IsUnique();
        builder.HasIndex(x => x.Pan)
            .IsUnique();
    }
}
