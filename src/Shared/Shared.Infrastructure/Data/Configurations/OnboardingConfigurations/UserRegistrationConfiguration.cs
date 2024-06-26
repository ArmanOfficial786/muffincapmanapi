namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class UserRegistrationConfiguration : IEntityTypeConfiguration<UserRegistration>
{
    public void Configure(EntityTypeBuilder<UserRegistration> builder)
    {
        builder.ToTable("user_registrations", Schemas.Onboarding);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SubmissionNo).HasDefaultValueSql("NEXT VALUE FOR " + Schemas.Onboarding + ".SubmissionNoSeq");
        builder.HasOne(x => x.Company)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
