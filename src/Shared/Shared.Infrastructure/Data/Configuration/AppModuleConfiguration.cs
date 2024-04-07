using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Security.Domain.Entities;
using App = Security.Domain.Entities.Application;

namespace Shared.Infrastructure.Data.Configuration;
public class AppModuleConfiguration
{
    public void Configure(EntityTypeBuilder<AppModule> builder)
    {
        builder.ToTable("app_module")
            .HasKey(m => m.Id);

        builder
            .HasOne<App>()
            .WithMany()
            .HasForeignKey("ApplicationId");
    }
}
