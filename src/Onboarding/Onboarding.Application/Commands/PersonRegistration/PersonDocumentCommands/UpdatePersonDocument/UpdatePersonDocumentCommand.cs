namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public record UpdatenstitutionDocumentCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public List<UpdatePersonDocumentModel> Documents { get; set; } = new();


    public UpdatenstitutionDocumentCommand(long submissionNo)
    {
        SubmissionNo = submissionNo;
    }
}

public class UpdatePersonDocumentModel
{
    public Guid? Id { get; set; }
    public string DocumentNo { get; set; }
    public string? IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string? File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public UpdatePersonDocumentModel(Guid? id, string documentNo, string? issuedBy, DateOnly? issueDate, string? file, Guid documentTypeId)
    {
        Id = id;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
