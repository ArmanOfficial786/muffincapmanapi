namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies", Schemas.Security);
        builder.HasMany<Agent>(x => x.Agents)
            .WithOne()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
