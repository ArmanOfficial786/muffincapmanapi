using App = Security.Domain.Entities.Application;

namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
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
