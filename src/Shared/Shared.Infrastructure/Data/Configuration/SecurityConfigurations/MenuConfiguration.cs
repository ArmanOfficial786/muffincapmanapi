namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("menus", Schemas.Security);

        builder.HasOne<Module>()
            .WithOne()
            .HasForeignKey<Module>("ModuleId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
