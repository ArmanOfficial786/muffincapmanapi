using Workflow.Domain.Entities.Setup;

namespace Workflow.Domain.Entities.Request;
public class ModuleRequest
{
    public Guid Id { get; private set; }
    public WorkFlowSetup Setup { get; private set; }
    public Guid ReferenceId { get; private set; }
    public List<RequestProcessing> Verifications { get; private set; } = [];

    public ModuleRequest(WorkFlowSetup setup, Guid referenceId)
    {
        Setup = setup;
        ReferenceId = referenceId; 
    }

#pragma warning disable CS8618
    private ModuleRequest() { }
}
