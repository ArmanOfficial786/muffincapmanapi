using System.ComponentModel;

namespace Security.Domain.Enums;
public enum VerificationModule
{ 
    [Description("Collection Center Role")]
    AgentRole,
    [Description("User Role")]
    UserRole,
    [Description("User")]
    User,
    [Description("KYC")]
    KYC,
    [Description("KYC Update")]
    KYCUpdate,
    [Description("Unit Purchase")]
    UnitPurchase,
    [Description("SIP Purchase")]
    SIPPurchase,
    [Description("Unit Redemption")]
    UnitRedemption,
    [Description("SIP Registration")]
    SIPRegistration,
    [Description("SIP Amendment")]
    SIPAmendment,
    [Description("Fund Collection")]
    FundCollection,
    [Description("SIP Cancellation")]
    SIPCancellation,
    [Description("Verification")]
    Workflow,
    [Description("Company Setup")]
    CompanySetup,
    [Description("Agent Setup")]
    AgentSetup,
    [Description("Scheme Setup")]
    SchemeSetup,
    [Description("Scheme Charge Setup")]
    SchemeChargeSetup,
    [Description("Scheme Parameter Setup")]
    SchemeParamSetup,
}
