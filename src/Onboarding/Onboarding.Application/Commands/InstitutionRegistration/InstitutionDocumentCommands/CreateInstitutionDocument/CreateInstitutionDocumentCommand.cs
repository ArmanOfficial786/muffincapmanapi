namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.CreateInstitutionDocument;
public record CreateInstitutionDocumentCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<InstitutionDocumentModel> Documents { get; set; }


    public CreateInstitutionDocumentCommand(Guid id, List<InstitutionDocumentModel> documents)
    {
        Id = id;
        Documents = documents;
    }
}

public class InstitutionDocumentModel
{
    public int SeqNo { get; set; }
    public string DocumentNo { get; set; }
    public string? IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string? File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public InstitutionDocumentModel(int seqNo, string documentNo, string? issuedBy, DateOnly? issueDate, string? file, Guid documentTypeId)
    {
        SeqNo = seqNo;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
