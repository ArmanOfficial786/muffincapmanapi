namespace Shared.Infrastructure.Data.Configuration.SecurityConfiguration;
public class CompanyConfiguration:IEntityTypeConfiguration<Company>
{
  public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("company", Schemas.Security);
        builder.HasMany<Agent>(x => x.Agents)
            .WithOne().
            HasForeignKey(x=>x.Id).
            OnDelete(DeleteBehavior.Restrict);
            
    }
}
