namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("modules", Schemas.Security);
        builder.HasOne<Menu>()
            .WithOne()
            .HasForeignKey<Menu>("MenuId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
