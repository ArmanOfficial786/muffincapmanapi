using Common.Application.ViewModel;

namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionDocuments;
public record UpdateKYCInstitutionDocumentCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public List<KYCDocumentViewModel> Documents { get; set; }
    public UpdateKYCInstitutionDocumentCommand(List<KYCDocumentViewModel> documents)
    {
        Documents = documents;
    }
}
