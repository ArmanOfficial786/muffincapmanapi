namespace Shared.Application.ViewModels.CommonViewModels;

public record LookupViewModel
{
    public Guid Id { get; set; }
    public string? NameEng { get; set; }
    public string? NameAlt { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Status Status { get; set; }

    public LookupViewModel(Guid id, string? nameeng, string? namealt, Status status)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
        Status = status;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DocumentType, LookupViewModel>();
            _ = CreateMap<OccupationType, LookupViewModel>();
            _ = CreateMap<RelationType, LookupViewModel>();

        }
    }
}
