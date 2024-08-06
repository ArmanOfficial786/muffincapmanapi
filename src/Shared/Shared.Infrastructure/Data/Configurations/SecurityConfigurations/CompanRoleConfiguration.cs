namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
internal class CompanRoleConfiguration : IEntityTypeConfiguration<CompanyRole>
{
    public void Configure(EntityTypeBuilder<CompanyRole> builder)
    {
        _ = builder.ToTable("company_roles", Schemas.Security);

        _ = builder
            .HasOne(x => x.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
