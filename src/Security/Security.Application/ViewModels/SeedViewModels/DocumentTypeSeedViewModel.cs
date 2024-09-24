using System.Text.Json.Serialization;

namespace Security.Application.ViewModels.SeedViewModels;
public class DocumentTypeSeedViewModel : LookupSeedViewModel
{
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DocumentTypeEnum TypeCode { get; set; }
    public string Note { get; set; }
    public string? Sample { get; set; }

    public DocumentTypeSeedViewModel(
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        DocumentTypeEnum typeCode,
        string note,
        string? sample,
        string nameEng,
        string nameAlt
    ) : base(nameEng, nameAlt)
    {
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
        Sample = sample;
    }
}
