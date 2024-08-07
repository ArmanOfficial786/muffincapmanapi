namespace Workflow.Domain.Entities.Request;
public class ModuleRequest : BaseEntity
{
    public Module Module { get; private set; }
    public Guid ReferenceId { get; private set; }
    [MaxLength(100)]
    public long SubmissionNo { get; private set; }
    public string Remarks { get; private set; }
    private readonly List<RequestProcessing> _verifications = [];
    public IReadOnlyCollection<RequestProcessing> Verifications => _verifications.AsReadOnly();

    public ModuleRequest(Module module, Guid referenceId, long submissionNo, string remarks)
    {
        Module = module;
        ReferenceId = referenceId;
        SubmissionNo = submissionNo;
        Remarks = remarks;
    }

#pragma warning disable CS8618
    private ModuleRequest() { }

    public void addVerification(RequestProcessing verification)
    {
        _verifications.Add(verification);
    }
}
