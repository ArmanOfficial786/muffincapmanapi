namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo {  get; set; }
    public List<PersonDocumentModel> Documents { get; set; }
    

    public CreatePersonDocumentCommand(long submissionNo, List<PersonDocumentModel> documents)
    {
        SubmissionNo = submissionNo;
        Documents = documents;
    }
}

public class PersonDocumentModel
{ 
    public string DocumentNo { get; init; }
    public DateOnly? IssueDate { get; set; }
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; }

    public PersonDocumentModel(string documentNo, DateOnly? issueDate, string file, Guid documentTypeId)
    {
        DocumentNo = documentNo;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
