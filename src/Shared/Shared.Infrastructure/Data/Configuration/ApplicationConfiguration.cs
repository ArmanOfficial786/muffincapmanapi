using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Security.Domain.Entities;

namespace Shared.Infrastructure.Data.Configuration;
public class ApplicationConfiguration
{
    public void Configure(EntityTypeBuilder<Security.Domain.Entities.Application> builder)
    {
        builder.ToTable("app_module")
            .HasKey(m => m.Id);
    }
}
