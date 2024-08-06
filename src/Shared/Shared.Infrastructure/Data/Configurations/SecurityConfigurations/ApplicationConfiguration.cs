using App = Security.Domain.Entities.Application;
namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ApplicationConfiguration : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        _ = builder.ToTable("applications", Schemas.Security);

        var seedApplications = new List<App>
        {
            SeedApplication.Security,
            SeedApplication.Workflow,
            SeedApplication.TranManagement,
            SeedApplication.SIPManagement,
            SeedApplication.Verification,
            SeedApplication.Setup,
            SeedApplication.Report,
            SeedApplication.Utilities,
            SeedApplication.Grievance,
            SeedApplication.OpenEnd,
            SeedApplication.ClosedEnd,
        };

        _ = builder.HasData(seedApplications);
    }
}

public class SeedApplication
{
    public static App Security = new(Guid.Parse("89de1083-5d8b-401c-8914-7f6cc1363fdf"), "Security", "Security", ApplicationEnum.Security);
    public static App Workflow = new(Guid.Parse("fdd7c968-47e9-44c8-8380-16be8e7ba2b7"), "Workflow", "Workflow", ApplicationEnum.Workflow);
    public static App TranManagement = new(Guid.Parse("360fda3b-b251-4ea1-ae81-a250fdbad0d3"), "TranManagement", "Transaction Management", ApplicationEnum.TranManagement);
    public static App SIPManagement = new(Guid.Parse("08af7fbe-ff9c-4d7a-a495-d96597f4a5da"), "SIPManagement", "SIP Management", ApplicationEnum.SIPManagement);
    public static App Verification = new(Guid.Parse("a91d7c3d-170f-4437-8991-e2515cc8dd15"), "Verification", "Verification", ApplicationEnum.Verification);
    public static App Setup = new(Guid.Parse("edd2d802-c0a0-4d95-996c-2fd6632e63c9"), "Setup", "Setup", ApplicationEnum.Setup);
    public static App Report = new(Guid.Parse("5ec9bac9-ca34-476f-9199-faa3a4d465d4"), "Report", "Report", ApplicationEnum.Report);
    public static App Utilities = new(Guid.Parse("cd9ea7a9-8ed8-4bc5-9387-7de29d3d2a32"), "Utilities", "Utilities", ApplicationEnum.Utilities);
    public static App Grievance = new(Guid.Parse("e19ef3c3-e151-4fc2-b668-790895994598"), "Grievance", "Grievance", ApplicationEnum.Grievance);
    public static App OpenEnd = new(Guid.Parse("4db85d93-d0f7-4352-bde5-230a04da7a8a"), "OpenEnd", "Open Ended Mutual Fund", ApplicationEnum.OpenEnd);
    public static App ClosedEnd = new(Guid.Parse("4774e101-4520-4d28-9b89-d211b930ff57"), "ClosedEnd", "Closed Ended Mutual Fund", ApplicationEnum.ClosedEnd);
}
