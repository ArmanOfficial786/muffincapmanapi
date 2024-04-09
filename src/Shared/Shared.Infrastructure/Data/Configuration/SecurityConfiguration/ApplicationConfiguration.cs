using App = Security.Domain.Entities.Application;
namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class ApplicationConfiguration : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.ToTable("applications", Schemas.Security);
    }
}
