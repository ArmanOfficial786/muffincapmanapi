namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class UserRegistrationConfiguration : IEntityTypeConfiguration<UserRegistration>
{
    public void Configure(EntityTypeBuilder<UserRegistration> builder)
    {
        _ = builder.ToTable("user_registrations", Schemas.Onboarding);
        _ = builder.HasKey(x => x.Id);
        //_ = builder.Property(x => x.SubmissionNo).HasDefaultValueSql("NEXT VALUE FOR " + Schemas.Onboarding + ".SubmissionNoSeq");
        _ = builder.HasOne(x => x.Company)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
