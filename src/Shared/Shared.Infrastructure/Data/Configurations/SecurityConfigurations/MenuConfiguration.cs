namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("menus", Schemas.Security);

        builder.HasOne<Module>()
            .WithOne()
            .HasForeignKey<Module>("ModuleId")
            .OnDelete(DeleteBehavior.Restrict);

        var seedMenu = new List<Menu>
        {
            SeedMenu.Security,
            SeedMenu.AgentRole,
            SeedMenu.UserRole,
            SeedMenu.User,
            SeedMenu.TranManagement,
            SeedMenu.UnitPurchase,
            SeedMenu.SIPPurchase,
            SeedMenu.UnitRedemption,
            SeedMenu.CustomerManagement,
            SeedMenu.KYC,
            SeedMenu.SIPRegistration,
            SeedMenu.SIPAmendment,
            SeedMenu.FundCollection,
            SeedMenu.SIPCancellation,
            SeedMenu.Workflow,
            SeedMenu.Verification,
            SeedMenu.Setup,
            SeedMenu.CompanySetup,
            SeedMenu.AgentSetup,
            SeedMenu.SchemeSetup,
            SeedMenu.SchemeChargeSetup,
            SeedMenu.SchemeParamSetup,
        };

        builder.HasData(seedMenu);
    }
}

public class SeedMenu
{
    private static DateTime LastUpdatedTime = DateTime.Parse("2024-06-06");
    #region Security - 1
    public static Menu Security = new(Guid.Parse("9a71e39c-1e80-423e-9d87-16586687575f"), "Security", "Security", 1, null, null, "FaShieldHalved", "red", true);
    public static Menu AgentRole = new(Guid.Parse("45bda341-5e70-495c-aecd-075efef1885b"), "Collection Center Role", "Role for Collection and Distribution Center Management", 1, "/security/agent-role", Security.Id, "FaUsersGear", "blue", true);
    public static Menu UserRole = new(Guid.Parse("37878e39-c706-427e-bc86-0e7d13c76665"), "User Role", "Role for User Management", 2, "/security/user-role", Security.Id, "FaUserGear", "blue", true);
    public static Menu User = new(Guid.Parse("5f35399e-05b3-42f1-8548-ab31b8cb731c"), "User", "User Management", 3, "/security/user", Security.Id, "FaUser", "blue", true);
    #endregion
    #region Tran Management - 2
    public static Menu TranManagement = new(Guid.Parse("619c4866-af0a-486f-87c8-58dead9af91f"), "Transaction Management", "Transaction Management", 2, null, null, "FaMoneyCheckDollar", "green", true);
    public static Menu UnitPurchase = new(Guid.Parse("937abe6b-437d-436a-9391-36dc69b21a9c"), "Unit Purchase", "Unit Purchase", 1, "/tran-management/unit-purchase", TranManagement.Id, "FaDollarSign", "blue", true);
    public static Menu SIPPurchase = new(Guid.Parse("4ce7e6ee-322f-4537-98dc-db4eef5d1c82"), "SIP Purchase", "SIP Installment Payment", 2, "/tran-management/sip-purchase", TranManagement.Id, "FaCoins", "blue", true);
    public static Menu UnitRedemption = new(Guid.Parse("36f80f0d-b57f-43ff-b221-3379f5f0e5b9"), "Unit Redemption", "Unit Redemption", 3, "/tran-management/unit-redemption", TranManagement.Id, "FaHandHoldingDolalr", "blue", true);
    #endregion
    #region Customer Management - 3
    public static Menu CustomerManagement = new(Guid.Parse("11cccec7-3515-4d60-99f6-2a1e7a91bfe5"), "Customer Management", "Customer Management", 3, null, null, "FaUsers", "blue", true);
    public static Menu KYC = new(Guid.Parse("b8b915d9-0f4f-4782-b476-c00735210d6f"), "KYC", "KYC", 1, "/customer-management/kyc", CustomerManagement.Id, "FaIdCard", "blue", true);
    public static Menu SIPRegistration = new(Guid.Parse("c30b1a5d-008f-4962-9412-98d6545dcb23"), "SIP Registration", "SIP Registration", 2, "/customer-management/sip-registration", CustomerManagement.Id, "FaPiggyBank", "blue", true);
    public static Menu SIPAmendment = new(Guid.Parse("f413d6cf-dc5f-46b5-867f-0cef19b25323"), "SIP Amendment", "SIP Amendment", 3, "/customer-management/sip-amendment", CustomerManagement.Id, "FaUserPen", "blue", true);
    public static Menu FundCollection = new(Guid.Parse("e62410ef-7b40-4df1-9b06-2286927b3567"), "Fund Collection", "Fund Collection", 4, "/customer-management/fund-collection", CustomerManagement.Id, "FaSackDollar", "blue", true);
    public static Menu SIPCancellation = new(Guid.Parse("25328828-2c74-4acc-8664-b1be37badf37"), "SIP Cancellation", "SIP Cancellation", 5, "/customer-management/sip-cancellation", CustomerManagement.Id, "FaUserSlash", "blue", true);
    #endregion
    #region Workflow - 4
    public static Menu Workflow = new(Guid.Parse("b17f7d22-e517-4980-b19d-9fac5fb3120e"), "Workflow", "Workflow", 4, null, null, "FaGears", "blue", false);
    #endregion
    #region Verification - 5
    public static Menu Verification = new(Guid.Parse("6f19e108-0047-474b-af6e-a061b937540a"), "Verification", "Verification", 5, "/verification", null, "FaListCheck", "green", true);
    #endregion
    #region Setup - 6
    public static Menu Setup = new(Guid.Parse("bf7aef37-ac82-48c6-a02c-a793fafb34be"), "Setup", "Setup", 6, null, null, "FaGears", "orange", true);
    public static Menu CompanySetup = new(Guid.Parse("55c5661b-62b7-425d-97ab-5a85810deca1"), "Company Setup", "Company Setup", 1, "/setup/company-setup", Setup.Id, "FaBuilding", "blue", true);
    public static Menu AgentSetup = new(Guid.Parse("032066f9-8df4-4081-93cf-11dea614ec4d"), "Collection Center Setup", "Collection Center Setup", 2, "/setup/agent-setup", Setup.Id, "FaShop", "blue", true);
    public static Menu SchemeSetup = new(Guid.Parse("96a3cd02-9109-4a7e-8307-31a647f5058d"), "Scheme Setup", "Scheme Setup", 3, "/setup/scheme-setup", Setup.Id, "FaCube", "blue", true);
    public static Menu SchemeChargeSetup = new(Guid.Parse("d5a888fe-9cba-4cbf-af20-34744c3196da"), "Scheme Charge", "Scheme Charge", 4, "/setup/scheme-charge", Setup.Id, "FaFileInvoiceDollar", "blue", true);
    public static Menu SchemeParamSetup = new(Guid.Parse("a3dfdfe2-614d-4ccd-af89-41371aad2aff"), "Scheme Parameter", "Scheme Parameter", 5, "/setup/scheme-parameter", Setup.Id, "FaSlider", "blue", true);
    #endregion
}
