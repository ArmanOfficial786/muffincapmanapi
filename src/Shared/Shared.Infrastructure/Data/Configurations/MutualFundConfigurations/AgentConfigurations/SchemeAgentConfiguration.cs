namespace Shared.Infrastructure.Data.Configurations.MutualFundConfigurations.AgentConfigurations;
internal class SchemeAgentConfiguration : IEntityTypeConfiguration<SchemeAgent>
{
    public void Configure(EntityTypeBuilder<SchemeAgent> builder)
    {
        builder.ToTable("scheme_agents", Schemas.MutualFund);
        //builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Scheme).WithMany().HasForeignKey(x=> x.SchemeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Agent).WithMany().HasForeignKey(x=> x.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Company).WithMany().HasForeignKey(x=> x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        
    }
}
