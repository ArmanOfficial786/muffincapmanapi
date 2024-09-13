namespace Shared.Infrastructure.Data.Configurations.WorkFlowConfigurations.RequestConfigurations;
internal class RequestProcessingConfiguration : IEntityTypeConfiguration<RequestProcessing>
{
    public void Configure(EntityTypeBuilder<RequestProcessing> builder)
    {
        _ = builder.ToTable("module_request_processing", Schemas.WorkFlow);

    }
}
