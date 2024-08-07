namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        _ = builder.ToTable("persons", Schemas.Common);
        _ = builder.HasKey(x => x.Id);
        //builder.HasIndex(x=>x.Boid)
        //    .IsUnique();
        _ = builder.HasMany(e => e.ContactInfos)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        _ = builder.HasMany(x => x.BankAccounts)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        _ = builder.HasMany(x => x.Relatives)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        _ = builder.HasMany(x => x.Addresses)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        _ = builder.HasMany(x => x.Occupations)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        _ = builder.HasIndex(x => x.Boid)
            .IsUnique();
        _ = builder.HasMany(x => x.Documents)
           .WithOne()
           .HasForeignKey("PersonId")
           .OnDelete(DeleteBehavior.Cascade)
           .IsRequired();
    }
}
