using Security.Domain.Enums;

namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("modules", Schemas.Security);
        builder.HasOne<Menu>()
            .WithOne()
            .HasForeignKey<Menu>("MenuId")
            .OnDelete(DeleteBehavior.Cascade);

        var seedModules = new List<Module>
        {
            SeedModule.AgentRole,
            SeedModule.UserRole,
            SeedModule.User,
            SeedModule.KYC,
            SeedModule.UnitPurchase,
            SeedModule.SIPPurchase,
            SeedModule.UnitRedemption,
            SeedModule.SIPRegistration,
            SeedModule.SIPAmendment,
            SeedModule.FundCollection,
            SeedModule.SIPCancellation,
            SeedModule.Verification,
            SeedModule.CompanySetup,
            SeedModule.AgentSetup,
            SeedModule.SchemeSetup,
            SeedModule.SchemeChargeSetup,
            SeedModule.SchemeParamSetup,
        };

        builder.HasData(seedModules);
    }
}

public class SeedModule
{
    private static DateTime LastUpdatedTime = DateTime.Parse("2024-06-06");
    public static Module AgentRole = new(Guid.Parse("e3c916fb-608f-42b3-87db-1c46ae5b5148"), SeedApplication.Security.Id, "AgentRole", "Collection Center Role", ModuleEnum.AgentRole, LastUpdatedTime, SeedMenu.AgentRole.Id);
    public static Module UserRole = new(Guid.Parse("ba51d83f-8c02-4fb5-922f-650b945b79b2"), SeedApplication.Security.Id, "UserRole", "User Role", ModuleEnum.UserRole, LastUpdatedTime, SeedMenu.UserRole.Id);
    public static Module User = new(Guid.Parse("65d5de5a-3b73-4e45-8775-1b3d6f144268"), SeedApplication.Security.Id, "User", "User", ModuleEnum.User, LastUpdatedTime, SeedMenu.User.Id);
    public static Module KYC = new(Guid.Parse("9d1f9141-1df7-4b9b-aee4-2452be5ec4af"), SeedApplication.Security.Id, "KYC", "KYC", ModuleEnum.KYC, LastUpdatedTime, SeedMenu.KYC.Id);
    public static Module UnitPurchase = new(Guid.Parse("c58b1b7d-544c-4db4-9e08-fbd4ebe026a8"), SeedApplication.TranManagement.Id, "UnitPurchase", "Unit Purchase", ModuleEnum.UnitPurchase, LastUpdatedTime, SeedMenu.UnitPurchase.Id);
    public static Module SIPPurchase = new(Guid.Parse("7374d8e1-b27f-4129-976e-4ac6ef3aaca5"), SeedApplication.TranManagement.Id, "SIPPurchase", "SIP Purchase", ModuleEnum.SIPPurchase, LastUpdatedTime, SeedMenu.SIPPurchase.Id);
    public static Module UnitRedemption = new(Guid.Parse("0e6a553c-8d8a-4ac8-83b7-0c599b632855"), SeedApplication.TranManagement.Id, "UnitRedemption", "Unit Redemption", ModuleEnum.UnitRedemption, LastUpdatedTime, SeedMenu.UnitRedemption.Id);
    public static Module SIPRegistration = new(Guid.Parse("38412364-bbe7-45a1-b7f0-c531b137461f"), SeedApplication.SIPManagement.Id, "SIPRegistration", "SIP Registration", ModuleEnum.SIPRegistration, LastUpdatedTime, SeedMenu.SIPRegistration.Id);
    public static Module SIPAmendment = new(Guid.Parse("7b31fc76-ceaf-44aa-9bf0-7f82cbf57795"), SeedApplication.SIPManagement.Id, "SIPAmendment", "SIP Amendment", ModuleEnum.SIPAmendment, LastUpdatedTime, SeedMenu.SIPAmendment.Id);
    public static Module FundCollection = new(Guid.Parse("642cfbab-b85b-4bb0-84b3-9e65f31e575f"), SeedApplication.SIPManagement.Id, "FundCollection", "Fund Collection", ModuleEnum.FundCollection, LastUpdatedTime, SeedMenu.FundCollection.Id);
    public static Module SIPCancellation = new(Guid.Parse("5dfb5688-89f5-43d6-afa2-678e35d63acd"), SeedApplication.SIPManagement.Id, "SIPCancellation", "SIP Cancellation", ModuleEnum.SIPCancellation, LastUpdatedTime, SeedMenu.SIPCancellation.Id);
    public static Module Verification = new(Guid.Parse("050aec59-e40b-423b-8b66-91d6f7036365"), SeedApplication.Verification.Id, "Verification", "Verification", ModuleEnum.Workflow, LastUpdatedTime, SeedMenu.Verification.Id);
    public static Module CompanySetup = new(Guid.Parse("cff04689-d991-44cf-8db7-442804fc04dd"), SeedApplication.Setup.Id, "CompanySetup", "Company Setup", ModuleEnum.CompanySetup, LastUpdatedTime, SeedMenu.CompanySetup.Id);
    public static Module AgentSetup = new(Guid.Parse("bac691df-54d0-43cc-936c-18e973870dff"), SeedApplication.Setup.Id, "AgentSetup", "Agent Setup", ModuleEnum.AgentSetup, LastUpdatedTime, SeedMenu.AgentSetup.Id);
    public static Module SchemeSetup = new(Guid.Parse("498f56f2-35ad-4af3-820f-612a9a8c5260"), SeedApplication.Setup.Id, "SchemeSetup", "Scheme Setup", ModuleEnum.SchemeSetup, LastUpdatedTime, SeedMenu.SchemeSetup.Id);
    public static Module SchemeChargeSetup = new(Guid.Parse("4358afbe-f510-4fd8-a43a-42c4e89ee234"), SeedApplication.Setup.Id, "SchemeChargeSetup", "Scheme Charge Setup", ModuleEnum.SchemeChargeSetup, LastUpdatedTime, SeedMenu.SchemeChargeSetup.Id);
    public static Module SchemeParamSetup = new(Guid.Parse("a405fb8c-4ce3-46be-bcbf-afdbf8d2a68c"), SeedApplication.Setup.Id, "SchemeParamSetup", "Scheme Parameter Setup", ModuleEnum.SchemeParamSetup, LastUpdatedTime, SeedMenu.SchemeParamSetup.Id);
}
