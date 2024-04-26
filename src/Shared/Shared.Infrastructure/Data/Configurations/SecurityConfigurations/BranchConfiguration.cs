namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches", Schemas.Security);

        builder.HasOne(x => x.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.RolesForUser)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
