namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public record CreatePersonDocumentCommand : IRequest<Response<PersonQueryViewModel>>
{
    public Guid Id { get; set; }
    public List<PersonDocumentModel> Documents { get; set; }


    public CreatePersonDocumentCommand(Guid id, List<PersonDocumentModel> documents)
    {
        Id = id;
        Documents = documents;
    }
}

public class PersonDocumentModel
{
    public string DocumentNo { get; set; }
    public string? IssuedBy { get; set; }
    public DateOnly? IssueDate { get; set; }
    public string? File { get; set; }
    public Guid DocumentTypeId { get; set; }

    public PersonDocumentModel(string documentNo, string? issuedBy, DateOnly? issueDate, string? file, Guid documentTypeId)
    {
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
