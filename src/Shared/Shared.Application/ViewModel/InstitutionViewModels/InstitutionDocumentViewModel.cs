namespace Shared.Application.ViewModel.InstitutionViewModels;
public class InstitutionDocumentViewModel
{
    public Guid DocumentId { get; init; }
    public int SeqNo { get; init; } 
    public string DocumentNo { get; init; }  
    public string File { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DocumentType DocumentType { get; init; }

    public InstitutionDocumentViewModel(Guid documentId, int seqNo, string documentNo , string file, DocumentType documentType)
    {
        DocumentId = documentId;
        SeqNo = seqNo;
        DocumentNo = documentNo; 
        File = file;
        DocumentType = documentType;
    }

    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<DirtyInstitutionDocument, InstitutionDocumentViewModel>();
        }
    }


}
