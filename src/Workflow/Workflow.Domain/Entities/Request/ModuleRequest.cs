using Workflow.Domain.Entities.Setup;

namespace Workflow.Domain.Entities.Request;
public class ModuleRequest : BaseEntity
{
    public Module Module { get; private set; }
    public Guid ReferenceId { get; private set; }
    private readonly List<RequestProcessing> _verifications = new();
    public IReadOnlyCollection<RequestProcessing> Verifications => _verifications.AsReadOnly();
    // public List<RequestProcessing> Verifications { get; private set; } = [];
    public string Remarks { get; private set; }

    public ModuleRequest(Module module, Guid referenceId, string remarks)
    {
        Module = module;
        ReferenceId = referenceId;
        Remarks = remarks;
    }

#pragma warning disable CS8618
    private ModuleRequest() { }

    public void addVerification(RequestProcessing verification)
    {
        _verifications.Add(verification);
    }
}
