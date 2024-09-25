//namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
//public class BranchConfiguration : IEntityTypeConfiguration<Branch>
//{
//    public void Configure(EntityTypeBuilder<Branch> builder)
//    {
//        _ = builder.ToTable("branches", Schemas.Security);

//        _ = builder.HasOne(x => x.Role)
//            .WithMany()
//            .OnDelete(DeleteBehavior.Restrict);

//        _ = builder.HasMany(x => x.RolesForUser)
//            .WithOne()
//            .OnDelete(DeleteBehavior.Cascade);
//    }
//}
