namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("persons", Schemas.Common); 
        builder.HasKey(x => x.Id);
        //builder.HasIndex(x=>x.Boid)
        //    .IsUnique();
        builder.HasMany(e => e.ContactInfos)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.BankAccounts)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Relatives)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Addresses)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasMany(x => x.Occupations)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasIndex(x => x.Boid)
            .IsUnique();
        builder.HasMany(x => x.Documents)
           .WithOne()
           .HasForeignKey("PersonId")
           .OnDelete(DeleteBehavior.Cascade)
           .IsRequired();
    }
}
