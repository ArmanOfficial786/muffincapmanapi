namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        _ = builder.ToTable("agents", Schemas.Security);

        _ = builder.HasOne(x => x.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        _ = builder.HasMany(x => x.RolesForBranch)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(x => x.ReferralCode)
            .IsUnique();

        _ = builder.HasOne(x => x.Company)
            .WithMany(x => x.Agents)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
