using App = Security.Domain.Entities.Application;
namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ApplicationConfiguration : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.ToTable("applications", Schemas.Security);
    }
}
