namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
internal class CompanRoleConfiguration : IEntityTypeConfiguration<CompanyRole>
{
    public void Configure(EntityTypeBuilder<CompanyRole> builder)
    {
        builder.ToTable("company_roles", Schemas.Security);

        builder
            .HasOne(x => x.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
