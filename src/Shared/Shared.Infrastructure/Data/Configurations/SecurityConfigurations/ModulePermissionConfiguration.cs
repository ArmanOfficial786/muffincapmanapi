using Security.Domain.Enums;

namespace Shared.Infrastructure.Data.Configurations.SecurityConfigurations;
public class ModulePermissionConfiguration : IEntityTypeConfiguration<ModulePermission>
{
    public void Configure(EntityTypeBuilder<ModulePermission> builder)
    {
        _ = builder.ToTable("module_permissions", Schemas.Security);
        _ = builder.HasKey
            (x => new
            {
                x.Id,
                x.Permission,
            });

        var seedModulePermissions = new List<ModulePermission>
        {
            SeedModulePermission.AgentRoleRead,
            SeedModulePermission.AgentRoleWrite,
            SeedModulePermission.AgentRoleUpdate,
            SeedModulePermission.AgentRoleDelete,
            SeedModulePermission.UserRoleRead,
            SeedModulePermission.UserRoleWrite,
            SeedModulePermission.UserRoleUpdate,
            SeedModulePermission.UserRoleDelete,
            SeedModulePermission.UserRead,
            SeedModulePermission.UserWrite,
            SeedModulePermission.UserUpdate,
            SeedModulePermission.UserDelete,
            SeedModulePermission.KYCRead,
            SeedModulePermission.KYCWrite,
            SeedModulePermission.KYCUpdate,
            SeedModulePermission.KYCDelete,
            SeedModulePermission.UnitPurchaseRead,
            SeedModulePermission.UnitPurchaseWrite,
            SeedModulePermission.UnitPurchaseUpdate,
            SeedModulePermission.UnitPurchaseDelete,
            SeedModulePermission.SIPPurchaseRead,
            SeedModulePermission.SIPPurchaseWrite,
            SeedModulePermission.SIPPurchaseUpdate,
            SeedModulePermission.SIPPurchaseDelete,
            SeedModulePermission.UnitRedemptionRead,
            SeedModulePermission.UnitRedemptionWrite,
            SeedModulePermission.UnitRedemptionUpdate,
            SeedModulePermission.UnitRedemptionDelete,
            SeedModulePermission.SIPRegistrationRead,
            SeedModulePermission.SIPRegistrationWrite,
            SeedModulePermission.SIPRegistrationUpdate,
            SeedModulePermission.SIPRegistrationDelete,
            SeedModulePermission.SIPAmendmentRead,
            SeedModulePermission.SIPAmendmentWrite,
            SeedModulePermission.SIPAmendmentUpdate,
            SeedModulePermission.SIPAmendmentDelete,
            SeedModulePermission.FundCollectionRead,
            SeedModulePermission.FundCollectionWrite,
            SeedModulePermission.FundCollectionUpdate,
            SeedModulePermission.FundCollectionDelete,
            SeedModulePermission.SIPCancellationRead,
            SeedModulePermission.SIPCancellationWrite,
            SeedModulePermission.SIPCancellationUpdate,
            SeedModulePermission.SIPCancellationDelete,
            SeedModulePermission.VerificationRead,
            SeedModulePermission.VerificationWrite,
            SeedModulePermission.VerificationUpdate,
            SeedModulePermission.VerificationDelete,
            SeedModulePermission.CompanySetupRead,
            SeedModulePermission.CompanySetupWrite,
            SeedModulePermission.CompanySetupUpdate,
            SeedModulePermission.CompanySetupDelete,
            SeedModulePermission.AgentSetupRead,
            SeedModulePermission.AgentSetupWrite,
            SeedModulePermission.AgentSetupUpdate,
            SeedModulePermission.AgentSetupDelete,
            SeedModulePermission.SchemeSetupRead,
            SeedModulePermission.SchemeSetupWrite,
            SeedModulePermission.SchemeSetupUpdate,
            SeedModulePermission.SchemeSetupDelete,
            SeedModulePermission.SchemeChargeSetupRead,
            SeedModulePermission.SchemeChargeSetupWrite,
            SeedModulePermission.SchemeChargeSetupUpdate,
            SeedModulePermission.SchemeChargeSetupDelete,
            SeedModulePermission.SchemeParamSetupRead,
            SeedModulePermission.SchemeParamSetupWrite,
            SeedModulePermission.SchemeParamSetupUpdate,
            SeedModulePermission.SchemeParamSetupDelete,
        };

        _ = builder.HasData(seedModulePermissions);
    }
}

public class SeedModulePermission
{
    public static ModulePermission AgentRoleRead = new(Guid.Parse("d3bb78e5-3794-4011-835b-4a2fb8b2f5f9"), SeedModule.AgentRole.Id, Permission.Read);
    public static ModulePermission AgentRoleWrite = new(Guid.Parse("4e95cdd9-c5ea-4058-9f51-f95749069d0f"), SeedModule.AgentRole.Id, Permission.Write);
    public static ModulePermission AgentRoleUpdate = new(Guid.Parse("5e42c685-2aa4-4493-8df0-f363b92c78f8"), SeedModule.AgentRole.Id, Permission.Update);
    public static ModulePermission AgentRoleDelete = new(Guid.Parse("9e9e3c40-ed8e-4d1b-bc5c-06b22848a4e9"), SeedModule.AgentRole.Id, Permission.Delete);
    public static ModulePermission UserRoleRead = new(Guid.Parse("e36b2ffe-d62d-4d0b-9f83-af4f98680d23"), SeedModule.UserRole.Id, Permission.Read);
    public static ModulePermission UserRoleWrite = new(Guid.Parse("a6e473f5-6ee9-4169-988a-56a9709476c0"), SeedModule.UserRole.Id, Permission.Write);
    public static ModulePermission UserRoleUpdate = new(Guid.Parse("2480df30-6774-4fda-b3d2-badbc5533747"), SeedModule.UserRole.Id, Permission.Update);
    public static ModulePermission UserRoleDelete = new(Guid.Parse("b3929a99-9370-40fe-ad4b-15cc5805d912"), SeedModule.UserRole.Id, Permission.Delete);
    public static ModulePermission UserRead = new(Guid.Parse("1fd57058-c21b-45fd-b041-a6acd567dadd"), SeedModule.User.Id, Permission.Read);
    public static ModulePermission UserWrite = new(Guid.Parse("85f46e4d-4c71-40bd-9e95-332c6e5fac48"), SeedModule.User.Id, Permission.Write);
    public static ModulePermission UserUpdate = new(Guid.Parse("7b42bc10-b660-47c5-9d20-efea95228f33"), SeedModule.User.Id, Permission.Update);
    public static ModulePermission UserDelete = new(Guid.Parse("20932684-0299-4fa3-b0cb-19e89506b1f4"), SeedModule.User.Id, Permission.Delete);
    public static ModulePermission KYCRead = new(Guid.Parse("1cc56c53-0e92-4e69-b799-ac115d9c6074"), SeedModule.KYC.Id, Permission.Read);
    public static ModulePermission KYCWrite = new(Guid.Parse("8b793b88-d34b-4593-a3f8-7a3e4c47fb01"), SeedModule.KYC.Id, Permission.Write);
    public static ModulePermission KYCUpdate = new(Guid.Parse("cb3d49c9-cfbc-4623-8866-5dabcab8f665"), SeedModule.KYC.Id, Permission.Update);
    public static ModulePermission KYCDelete = new(Guid.Parse("40636053-2f69-4971-b698-87addd7bb646"), SeedModule.KYC.Id, Permission.Delete);
    public static ModulePermission UnitPurchaseRead = new(Guid.Parse("fc4ec871-2ffa-4a26-a784-3552e4f546a0"), SeedModule.UnitPurchase.Id, Permission.Read);
    public static ModulePermission UnitPurchaseWrite = new(Guid.Parse("c2642f30-7ce4-44c7-b3bf-367e1e8bcaad"), SeedModule.UnitPurchase.Id, Permission.Write);
    public static ModulePermission UnitPurchaseUpdate = new(Guid.Parse("08d152e4-5373-48d6-98d6-7ce1bebfdeac"), SeedModule.UnitPurchase.Id, Permission.Update);
    public static ModulePermission UnitPurchaseDelete = new(Guid.Parse("80d2d536-b620-4ba9-ae90-19bcd7ecfd0f"), SeedModule.UnitPurchase.Id, Permission.Delete);
    public static ModulePermission SIPPurchaseRead = new(Guid.Parse("fa956520-21ef-4fbd-8648-fa484ea9da49"), SeedModule.SIPPurchase.Id, Permission.Read);
    public static ModulePermission SIPPurchaseWrite = new(Guid.Parse("68a328eb-1f17-41cb-a46b-36d770e56d71"), SeedModule.SIPPurchase.Id, Permission.Write);
    public static ModulePermission SIPPurchaseUpdate = new(Guid.Parse("72cb2854-a02b-4e2e-871d-77edef3f9934"), SeedModule.SIPPurchase.Id, Permission.Update);
    public static ModulePermission SIPPurchaseDelete = new(Guid.Parse("84f5d4a3-3e45-4144-a323-4e34151573ba"), SeedModule.SIPPurchase.Id, Permission.Delete);
    public static ModulePermission UnitRedemptionRead = new(Guid.Parse("40dd3b9a-5ce9-47e9-b0b7-38babc248c82"), SeedModule.UnitRedemption.Id, Permission.Read);
    public static ModulePermission UnitRedemptionWrite = new(Guid.Parse("823a933d-00ef-4ab7-b783-095ace6de1aa"), SeedModule.UnitRedemption.Id, Permission.Write);
    public static ModulePermission UnitRedemptionUpdate = new(Guid.Parse("97a2adce-362f-430f-a513-2ba1cdb428a4"), SeedModule.UnitRedemption.Id, Permission.Update);
    public static ModulePermission UnitRedemptionDelete = new(Guid.Parse("535ab203-b017-42ee-9bb3-fcd00bad22fe"), SeedModule.UnitRedemption.Id, Permission.Delete);
    public static ModulePermission SIPRegistrationRead = new(Guid.Parse("35980bc5-ccb9-428c-8152-90129fedf4db"), SeedModule.SIPRegistration.Id, Permission.Read);
    public static ModulePermission SIPRegistrationWrite = new(Guid.Parse("d0438a6d-576b-40d7-bed6-36578d6aa15b"), SeedModule.SIPRegistration.Id, Permission.Write);
    public static ModulePermission SIPRegistrationUpdate = new(Guid.Parse("f6563701-85d5-4824-8910-047730e7d9f2"), SeedModule.SIPRegistration.Id, Permission.Update);
    public static ModulePermission SIPRegistrationDelete = new(Guid.Parse("e63b11fe-5b4b-4229-92dd-b392751365e8"), SeedModule.SIPRegistration.Id, Permission.Delete);
    public static ModulePermission SIPAmendmentRead = new(Guid.Parse("a4e9d88b-ded6-43ab-bba6-40e3d56bd0d0"), SeedModule.SIPAmendment.Id, Permission.Read);
    public static ModulePermission SIPAmendmentWrite = new(Guid.Parse("23dc3acf-9364-4413-aa1e-e7ce6d367793"), SeedModule.SIPAmendment.Id, Permission.Write);
    public static ModulePermission SIPAmendmentUpdate = new(Guid.Parse("ae0333e2-0b57-40be-8a0b-48c5d9debf3b"), SeedModule.SIPAmendment.Id, Permission.Update);
    public static ModulePermission SIPAmendmentDelete = new(Guid.Parse("c5b2a003-cafc-4b38-8c2b-b820d3b348f7"), SeedModule.SIPAmendment.Id, Permission.Delete);
    public static ModulePermission FundCollectionRead = new(Guid.Parse("6026a9b3-4835-4fe5-a078-639f6d83332f"), SeedModule.FundCollection.Id, Permission.Read);
    public static ModulePermission FundCollectionWrite = new(Guid.Parse("6892ad98-e442-4a07-98f2-c081aa83cf02"), SeedModule.FundCollection.Id, Permission.Write);
    public static ModulePermission FundCollectionUpdate = new(Guid.Parse("2eb88380-0f2f-43b4-8fc0-60cac91af921"), SeedModule.FundCollection.Id, Permission.Update);
    public static ModulePermission FundCollectionDelete = new(Guid.Parse("94fe1057-1e1a-4347-9baa-f48ea224ff62"), SeedModule.FundCollection.Id, Permission.Delete);
    public static ModulePermission SIPCancellationRead = new(Guid.Parse("1a38772e-8627-4ba5-bacc-f1c4d50890b3"), SeedModule.SIPCancellation.Id, Permission.Read);
    public static ModulePermission SIPCancellationWrite = new(Guid.Parse("65b6adec-ef72-493c-bb89-a63ca043c588"), SeedModule.SIPCancellation.Id, Permission.Write);
    public static ModulePermission SIPCancellationUpdate = new(Guid.Parse("ca7d6caa-9776-4078-9e0e-07f69e3d10e2"), SeedModule.SIPCancellation.Id, Permission.Update);
    public static ModulePermission SIPCancellationDelete = new(Guid.Parse("58ae713d-9984-4602-8313-ebae84f45e00"), SeedModule.SIPCancellation.Id, Permission.Delete);
    public static ModulePermission VerificationRead = new(Guid.Parse("54da5069-5d76-4832-82af-911c55ee0c4f"), SeedModule.Verification.Id, Permission.Read);
    public static ModulePermission VerificationWrite = new(Guid.Parse("a3fe37f2-bb48-4308-9675-875c91ca31f3"), SeedModule.Verification.Id, Permission.Write);
    public static ModulePermission VerificationUpdate = new(Guid.Parse("bff54b14-e102-41b3-9309-1d1e673e16c8"), SeedModule.Verification.Id, Permission.Update);
    public static ModulePermission VerificationDelete = new(Guid.Parse("ace7384c-f3c3-46d5-bcec-d484ba1ea1fe"), SeedModule.Verification.Id, Permission.Delete);
    public static ModulePermission CompanySetupRead = new(Guid.Parse("d6e7b21f-d863-41ab-b226-ef61dd14cec9"), SeedModule.CompanySetup.Id, Permission.Read);
    public static ModulePermission CompanySetupWrite = new(Guid.Parse("d32f470b-f328-440b-ae97-2ded72c41f0d"), SeedModule.CompanySetup.Id, Permission.Write);
    public static ModulePermission CompanySetupUpdate = new(Guid.Parse("c1a3ddc4-5408-44eb-872c-3a41fbc02881"), SeedModule.CompanySetup.Id, Permission.Update);
    public static ModulePermission CompanySetupDelete = new(Guid.Parse("858d02d7-e675-4d30-8c79-915387f54800"), SeedModule.CompanySetup.Id, Permission.Delete);
    public static ModulePermission AgentSetupRead = new(Guid.Parse("65d68751-be45-4997-92f4-ecec0467486e"), SeedModule.AgentSetup.Id, Permission.Read);
    public static ModulePermission AgentSetupWrite = new(Guid.Parse("e002fba4-44fd-4114-be3a-e8df4b74b7a6"), SeedModule.AgentSetup.Id, Permission.Write);
    public static ModulePermission AgentSetupUpdate = new(Guid.Parse("a1971301-0aaa-43b5-8223-0c6395a80fb8"), SeedModule.AgentSetup.Id, Permission.Update);
    public static ModulePermission AgentSetupDelete = new(Guid.Parse("3394168e-d491-408c-8ed2-e3188e637df5"), SeedModule.AgentSetup.Id, Permission.Delete);
    public static ModulePermission SchemeSetupRead = new(Guid.Parse("eebc74ce-9454-4edc-a799-a13468fbfd84"), SeedModule.SchemeSetup.Id, Permission.Read);
    public static ModulePermission SchemeSetupWrite = new(Guid.Parse("46c5b5d6-21c0-4085-8fbb-1d0c8ddf9c18"), SeedModule.SchemeSetup.Id, Permission.Write);
    public static ModulePermission SchemeSetupUpdate = new(Guid.Parse("90766acf-0ba2-48c2-8cc5-eb2bab3f2591"), SeedModule.SchemeSetup.Id, Permission.Update);
    public static ModulePermission SchemeSetupDelete = new(Guid.Parse("0f8709c0-8866-4316-b698-ddcbd04a8979"), SeedModule.SchemeSetup.Id, Permission.Delete);
    public static ModulePermission SchemeChargeSetupRead = new(Guid.Parse("cfee65bf-9c80-43a5-b961-c04dac01560c"), SeedModule.SchemeChargeSetup.Id, Permission.Read);
    public static ModulePermission SchemeChargeSetupWrite = new(Guid.Parse("8271152b-a6c1-44c7-88da-84dee9164024"), SeedModule.SchemeChargeSetup.Id, Permission.Write);
    public static ModulePermission SchemeChargeSetupUpdate = new(Guid.Parse("7b8d85db-31e7-4b32-9241-5fd47dc8bd3d"), SeedModule.SchemeChargeSetup.Id, Permission.Update);
    public static ModulePermission SchemeChargeSetupDelete = new(Guid.Parse("80e047ac-9f65-4bcc-b842-e99ff772cb96"), SeedModule.SchemeChargeSetup.Id, Permission.Delete);
    public static ModulePermission SchemeParamSetupRead = new(Guid.Parse("d6001bd0-5606-4767-838c-9fba06dad78b"), SeedModule.SchemeParamSetup.Id, Permission.Read);
    public static ModulePermission SchemeParamSetupWrite = new(Guid.Parse("efd4da99-3f86-431f-8956-91c60ce9e63b"), SeedModule.SchemeParamSetup.Id, Permission.Write);
    public static ModulePermission SchemeParamSetupUpdate = new(Guid.Parse("eebb9272-8022-452e-ad1c-bd6e565f61b9"), SeedModule.SchemeParamSetup.Id, Permission.Update);
    public static ModulePermission SchemeParamSetupDelete = new(Guid.Parse("fa75095c-5f3f-4240-8adb-7c8f016fcda6"), SeedModule.SchemeParamSetup.Id, Permission.Delete);
}
