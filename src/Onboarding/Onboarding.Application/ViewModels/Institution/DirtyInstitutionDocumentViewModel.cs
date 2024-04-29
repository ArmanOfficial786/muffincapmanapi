namespace Onboarding.Application.ViewModels.Institution;
public class DirtyInstitutionDocumentViewModel
{
    public Guid DocumentId { get; init; }
    public int SeqNo { get; init; } 
    public string DocumentNo { get; init; }  
    public string File { get; init; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DocumentType DocumentType { get; init; }

    public DirtyInstitutionDocumentViewModel(Guid documentId, int seqNo, string documentNo , string file, DocumentType documentType)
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
            CreateMap<DirtyInstitutionDocument, DirtyInstitutionDocumentViewModel>();
        }
    }


}
