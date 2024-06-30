namespace Workflow.Application.ViewModels;
public record VerificationModuleCountViewModel(
    Guid ModuleId,
    string ModuleName,
    int Count
);
