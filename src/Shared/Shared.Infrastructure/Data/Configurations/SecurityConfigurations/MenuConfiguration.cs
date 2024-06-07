namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("menus", Schemas.Security);

        builder.HasOne<Module>()
            .WithOne()
            .HasForeignKey<Module>("ModuleId")
            .OnDelete(DeleteBehavior.Restrict);

        var seedMenu = new List<Menu>
        {
            new()
        }
    }
}
