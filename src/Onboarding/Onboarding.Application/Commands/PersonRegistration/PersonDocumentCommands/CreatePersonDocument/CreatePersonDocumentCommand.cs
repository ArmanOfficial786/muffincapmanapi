namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommand : IRequest<Response<PersonDocumentQueryViewModel>>
{
    public string DocumentNo { get; init; }
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; }

    public CreatePersonDocumentCommand(string documentNo, string file, Guid documentTypeId)
    {
        DocumentNo = documentNo;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
