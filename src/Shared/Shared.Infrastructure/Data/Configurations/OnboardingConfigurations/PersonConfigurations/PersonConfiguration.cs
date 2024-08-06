namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<DirtyPerson>
{
    public void Configure(EntityTypeBuilder<DirtyPerson> builder)
    {
        _ = builder.ToTable("persons", Schemas.Onboarding);
        _ = builder.HasKey(x => x.Id);
        //builder.HasIndex(x=>x.Boid)
        //    .IsUnique();

        _ = builder.HasMany(x => x.Contacts)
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
        _ = builder.HasMany(x => x.Documents)
            .WithOne()
            .HasForeignKey("PersonId")
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
