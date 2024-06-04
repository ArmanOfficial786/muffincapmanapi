using System.ComponentModel;

namespace Security.Domain.Enums;
public enum ModuleEnum
{ 
    [Description("Security")]
    Security,
    [Description("Workflow")]
    Workflow,
    [Description("Transaction Management")]
    TranManagement,
    [Description("SIP Management")]
    SIPManagement,
    [Description("Verification")]
    Verification,
    [Description("Setup")]
    Setup,
    [Description("Report")]
    Report,
    [Description("Utilities")]
    Utilities,
    [Description("Grievance")]
    Grievance,
    [Description("Open Ended Mutual Fund")]
    OpenEnd,
    [Description("Closed Ended Mutual Fund")]
    ClosedEnd,
}
