using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonDocuments;
public record UpdateKYCPersonDocumentCommand : IRequest<Response<PersonQueryViewModel>>
{
    public List<KYCDocumentViewModel> Documents { get; set; }
    public UpdateKYCPersonDocumentCommand(List<KYCDocumentViewModel> documents)
    {
        Documents = documents;
    }
}
