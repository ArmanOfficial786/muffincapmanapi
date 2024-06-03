namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("agents", Schemas.Security);

        builder.HasOne(x => x.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.RolesForBranch)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => x.ReferralCode)
            .IsUnique();

        builder.HasOne(x => x.Company)
            .WithMany(x => x.Agents)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
