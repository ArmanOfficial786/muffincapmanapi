namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.UpdateInstitutionDocument;
public record UpdateInstitutionDocumentCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<UpdateInstitutionDocumentModel> Documents { get; set; } = new();


    public UpdateInstitutionDocumentCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
    }
}

public class UpdateInstitutionDocumentModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; set; }
    public string DocumentNo { get; set; }
    public string? IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string? File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public UpdateInstitutionDocumentModel(Guid? id, int seqNo, string documentNo, string? issuedBy, DateOnly? issueDate, string? file, Guid documentTypeId)
    {
        Id = id;
        SeqNo = seqNo;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
