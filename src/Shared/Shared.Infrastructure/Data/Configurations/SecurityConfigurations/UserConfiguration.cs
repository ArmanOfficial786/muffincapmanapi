namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", Schemas.Security);

        builder
            .HasOne(u => u.EntryBy)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
