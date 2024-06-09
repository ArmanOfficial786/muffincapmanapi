using Workflow.Domain.Entities.Setup;

namespace Workflow.Domain.Entities.Request;
public class ModuleRequest
{
    public Guid Id { get; private set; }
    public Module Module { get; private set; }
    public Guid ReferenceId { get; private set; }
    public List<RequestProcessing> Verifications { get; private set; } = [];

    public ModuleRequest(Module module, Guid referenceId)
    {
        Module = module;
        ReferenceId = referenceId; 
    }

#pragma warning disable CS8618
    private ModuleRequest() { }
}
