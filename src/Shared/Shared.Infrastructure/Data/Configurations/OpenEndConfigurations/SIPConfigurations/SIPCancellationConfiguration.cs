
using OpenEnd.Domain.Entities.CancellationEntities;

namespace Shared.Infrastructure.Data.Configurations.OpenEndConfigurations.SIPConfigurations;
internal class SIPCancellationConfiguration : IEntityTypeConfiguration<SIPCancellation>
{
    public void Configure(EntityTypeBuilder<SIPCancellation> builder)
    {
        _ = builder.ToTable("sip_cancellations", Schemas.OpenEnd);
        _ = builder.HasOne(x => x.CustomerSIP).WithMany(c => c.SIPCancellations).OnDelete(DeleteBehavior.Restrict);
    }
}
