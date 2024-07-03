namespace Workflow.Application.Interfaces;
public interface IVerificationService
{
    public Task<List<VerificationModuleCountViewModel>> ModuleCount();
    public Task<List<VerificationListViewModel>> VerificationList(Guid moduleId);
}
